namespace OrganisationRegistry.Infrastructure.Authorization;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using OrganisationRegistry.Infrastructure.Authorization.Restrictions;
using OrganisationRegistry.Infrastructure.Configuration;

/// <summary>
/// Static translation from ACM/IDM Client-Credentials <c>scope</c> claim values
/// to the internal <see cref="PermissionSet"/> language.
///
/// Unknown / unmapped scopes fail closed (return <see cref="PermissionSet.Empty"/>)
/// and emit a Serilog warning throttled to once per scope per process. Only
/// scopes registered here participate in permission translation; other tokens
/// carrying unrelated scope values are ignored silently.
/// </summary>
public static class ScopePermissionMap
{
    private static readonly IReadOnlyDictionary<string, PermissionSet> Map =
        new Dictionary<string, PermissionSet>(StringComparer.Ordinal)
        {
            [AcmIdmConstants.Scopes.OrafinBeheerder] = PermissionSet.Of(
                Permission.CanReadOrafin),

            [AcmIdmConstants.Scopes.Info] = PermissionSet.Of(
                Permission.CanReadInfoEndpoints),

            // TestClient is used by integration tests and dev harnesses to
            // impersonate a full admin. This is the single source of truth
            // for the TestClient permission set — SecurityService.GetRequiredUser
            // resolves WellknownUsers.TestClient's permissions from here.
            [AcmIdmConstants.Scopes.TestClient] = PermissionSet.Of(
                Permission.CanManageChildren,
                Permission.CanManageParent,
                Permission.CanManageOrganisation,
                Permission.CanManageOrganisationInfoLimitedToVlimpers,
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                Permission.CanTerminateOrganisation,
                Permission.CanCreateOrganisations,
                Permission.CanManageContacts,
                Permission.CanViewOrganisationFunctions,
                Permission.CanManageFunctions,
                Permission.CanManageBodies,
                Permission.BodiesCanManageContacts,
                Permission.BodiesCanManageSeats,
                Permission.BodiesCanManageMandates,
                Permission.BodiesCanManageLifecycles,
                Permission.BodiesCanManageOrganisations,
                Permission.BodiesCanManageClassifications,
                Permission.BodiesCanManageFormalFrameworks,
                Permission.BodiesCanManageMep,
                Permission.CanManageKeys,
                Permission.CanManageLabels,
                Permission.CanViewOrganisationCapacities,
                Permission.CanManageCapacities,
                Permission.CanManageLocations,
                Permission.CanManageBuildings,
                Permission.CanManageFormalFrameworks,
                Permission.CanManageOrganisationClassifications,
                Permission.CanManageRegulations,
                Permission.CanManageRelations,
                Permission.CanManageKbo,
                Permission.CanImport,
                Permission.CanManageVlimpers,
                Permission.CanViewOrganisationKbo,
                Permission.CanViewOrganisationVlimpers,
                Permission.DelegationsRead,
                Permission.DelegationsWrite,
                Permission.DelegationsDelete,
                Permission.CanReadConfiguration,
                Permission.System,

                Permission.PeopleWrite,
                Permission.PeopleFunctionsRead,
                Permission.PeopleCapacitiesRead,

                Permission.ParametersRead,
                Permission.ParametersLocationsWrite,
                Permission.ParametersBuildingsWrite,
                Permission.ParametersInformationSystemsWrite,
                Permission.ParametersInformationSystemsDelete,
                Permission.ParametersOrganisationClassificationsWrite,
                Permission.ParametersOrganisationClassificationTypesWrite,
                Permission.ParametersBodyClassificationsWrite,
                Permission.ParametersBodyClassificationTypesWrite,
                Permission.ParametersOrganisationRelationTypesWrite,
                Permission.ParametersFormalFrameworksWrite,
                Permission.ParametersFormalFrameworkCategoriesWrite,
                Permission.ParametersLifecyclePhaseTypesWrite,
                Permission.ParametersCapacitiesWrite,
                Permission.ParametersCapacitiesDelete,
                Permission.ParametersFunctionTypesWrite,
                Permission.ParametersFunctionTypesDelete,
                Permission.ParametersContactTypesWrite,
                Permission.ParametersLabelTypesWrite,
                Permission.ParametersPurposesWrite,
                Permission.ParametersSeatTypesWrite,
                Permission.ParametersMandateRoleTypesWrite,
                Permission.ParametersLocationTypesWrite,
                Permission.ParametersRegulationThemesWrite,
                Permission.ParametersRegulationSubThemesWrite),
        };

    private static readonly ConcurrentDictionary<string, byte> LoggedUnknownScopes =
        new(StringComparer.Ordinal);

    /// <summary>
    /// Returns the <see cref="PermissionSet"/> for a single scope string.
    /// Scopes not present in the map return <see cref="PermissionSet.Empty"/>
    /// without logging — only registered-but-unmapped scopes would log, and
    /// currently every registered scope is mapped, so this path is silent.
    /// </summary>
    public static PermissionSet For(string? scope, ILogger? logger = null)
    {
        if (string.IsNullOrEmpty(scope))
            return PermissionSet.Empty;

        return Map.TryGetValue(scope, out var permissions)
            ? permissions
            : PermissionSet.Empty;
    }

    /// <summary>
    /// Returns the union of permissions across all supplied scopes. Only
    /// scopes recognised by <see cref="AcmIdmConstants.Scopes"/> contribute;
    /// unrecognised scopes are ignored silently (they belong to unrelated
    /// resource servers). A throttled warning is emitted once per process
    /// per scope that starts with the org-registry prefix but is unmapped.
    /// </summary>
    public static PermissionSet For(IEnumerable<string>? scopes, ILogger? logger = null)
    {
        if (scopes is null)
            return PermissionSet.Empty;

        var union = PermissionSet.Empty;
        foreach (var scope in scopes)
        {
            if (string.IsNullOrEmpty(scope))
                continue;

            if (Map.TryGetValue(scope, out var permissions))
            {
                union = union.Union(permissions);
                continue;
            }

            if (scope.StartsWith("dv_organisatieregister_", StringComparison.Ordinal)
                && LoggedUnknownScopes.TryAdd(scope, 0))
            {
                logger?.LogWarning(
                    "Unknown organisation-registry scope {Scope} encountered during permission translation; ignoring (fail-closed).",
                    scope);
            }
        }

        return union;
    }

    public static PermissionSet For(
        IEnumerable<string>? scopes,
        IOrganisationRegistryConfiguration configuration,
        ILogger? logger = null)
    {
        var list = scopes?.ToList() ?? [];
        var union = For(list, logger);

        var orafinKeyTypes = configuration?.Authorization?.KeyIdsAllowedOnlyForOrafin;
        if (!list.Contains(AcmIdmConstants.Scopes.OrafinBeheerder) || orafinKeyTypes is not { Length: > 0 })
            return union;   // fail closed: no configured Orafin key types means no key right (the gate answers 403)

        return union.Union(PermissionSet.Of(
            Permission.CanManageKeys.RestrictedTo(KeyRestrictions.AllowList(orafinKeyTypes))));
    }

    /// <summary>Test-only: clears the unknown-scope throttle memory.</summary>
    internal static void ResetThrottleState() => LoggedUnknownScopes.Clear();
}
