namespace OrganisationRegistry.Api.Backoffice.Organisation;

using System;
using OrganisationRegistry.Handling.Authorization;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Restrictions;

/// <summary>
/// Per-organisation capability summary for the current caller, returned in the <c>permissions</c> property of the
/// organisation detail response so the UI can gate tabs and actions without
/// re-deriving authorization.
///
/// Each feature flag answers "may this user manage <em>at least</em> this feature
/// on this organisation?". For resource-typed permissions (capacities, formal
/// frameworks, classifications, keys) the check uses an empty resource context,
/// which yields vacuous truth: the flag is true when the user holds the
/// permission for this organisation scope, regardless of the specific resource
/// subset they are allowed to touch. Row-level rights remain enforced by the
/// individual sub-resource endpoints.
/// </summary>
public class OrganisationPermissions
{
    /// <summary>
    /// Whether the caller may edit at least one organisation-info field
    /// (general <c>PUT /organisations/{id}</c>, or either of the split
    /// <c>limitedtovlimpers</c> / <c>notlimitedtovlimpers</c> endpoints).
    /// True when the caller holds any of <see cref="Permission.CanManageOrganisation"/>
    /// (AlgemeenBeheerder/Developer), <see cref="Permission.CanManageOrganisationInfoLimitedToVlimpers"/>
    /// (VlimpersBeheerder for organisations under Vlimpers management), or
    /// <see cref="Permission.CanManageOrganisationInfoNotLimitedToVlimpers"/>
    /// (DecentraalBeheerder for their own organisation).
    /// </summary>
    public bool CanEdit { get; }

    /// <summary>
    /// Whether the caller may terminate this organisation (PUT .../terminate).
    /// True for an unrestricted <see cref="Permission.CanTerminateOrganisation"/> holder
    /// (AlgemeenBeheerder/Developer), or for a VlimpersBeheerder when this
    /// organisation is under Vlimpers management. DecentraalBeheerder never holds
    /// this permission.
    /// </summary>
    public bool CanDelete { get; }
    /// <summary>Whether the caller may manage the child organisations of this organisation. Requires <see cref="Permission.CanManageChildren"/>. Also depends on whether the organisation is under Vlimpers management.</summary>
    public bool CanManageChildren { get; }
    /// <summary>Whether the caller may manage the contacts of this organisation. Requires <see cref="Permission.CanManageContacts"/>.</summary>
    public bool CanManageContacts { get; }
    /// <summary>Whether the caller may manage the locations of this organisation. Requires <see cref="Permission.CanManageLocations"/>.</summary>
    public bool CanManageLocations { get; }
    /// <summary>Whether the caller may manage the buildings of this organisation. Requires <see cref="Permission.CanManageBuildings"/>.</summary>
    public bool CanManageBuildings { get; }
    /// <summary>Whether the caller may manage the functions of this organisation. Requires <see cref="Permission.CanManageFunctions"/>.</summary>
    public bool CanManageFunctions { get; }
    /// <summary>Whether the caller may manage the capacities (hoedanigheden) of this organisation. Requires <see cref="Permission.CanManageCapacities"/>. True when the caller may manage at least some capacities; individual rows are checked through their own <c>permissions</c>.</summary>
    public bool CanManageCapacities { get; }

    /// <summary>
    /// Whether the caller may view (but not necessarily manage) this
    /// organisation's Functies list. True when the caller holds either
    /// <see cref="Permission.CanManageFunctions"/> (manage implies view) or
    /// the standalone read-only <see cref="Permission.CanViewOrganisationFunctions"/>
    /// (e.g. <see cref="Role.VoMedewerker"/>).
    /// </summary>
    public bool CanViewFunctions { get; }

    /// <summary>
    /// Whether the caller may view (but not necessarily manage) this
    /// organisation's Hoedanigheden list. True when the caller holds either
    /// <see cref="Permission.CanManageCapacities"/> (manage implies view) or
    /// the standalone read-only <see cref="Permission.CanViewOrganisationCapacities"/>
    /// (e.g. <see cref="Role.VoMedewerker"/>).
    /// </summary>
    public bool CanViewCapacities { get; }
    /// <summary>Whether the caller may manage the classifications of this organisation. Requires <see cref="Permission.CanManageOrganisationClassifications"/>. True when the caller may manage at least some classification types; individual rows are checked through their own <c>permissions</c>.</summary>
    public bool CanManageClassifications { get; }
    /// <summary>Whether the caller may manage the formal frameworks (toepassingsgebieden) of this organisation. Requires <see cref="Permission.CanManageFormalFrameworks"/>. True when the caller may manage at least some formal frameworks; individual rows are checked through their own <c>permissions</c>.</summary>
    public bool CanManageFormalFrameworks { get; }
    /// <summary>Whether the caller may manage the keys (sleutels) of this organisation. Requires <see cref="Permission.CanManageKeys"/>. True when the caller may manage at least some key types; individual rows are checked through their own <c>permissions</c>.</summary>
    public bool CanManageKeys { get; }
    /// <summary>Whether the caller may manage the relations of this organisation. Requires <see cref="Permission.CanManageRelations"/>.</summary>
    public bool CanManageRelations { get; }
    /// <summary>Whether the caller may manage the labels (benamingen) of this organisation. Requires <see cref="Permission.CanManageLabels"/>. True when the caller may manage at least some label types; individual rows are checked through their own <c>permissions</c>.</summary>
    public bool CanManageLabels { get; }
    /// <summary>Whether the caller may manage the regulations of this organisation. Requires <see cref="Permission.CanManageRegulations"/>. Not scoped to this organisation.</summary>
    public bool CanManageRegulations { get; }
    /// <summary>Whether the caller may manage the the KBO link of this organisation. Requires <see cref="Permission.CanManageKbo"/>. Not scoped to this organisation.</summary>
    public bool CanManageKbo { get; }
    /// <summary>Whether the caller may manage the the Vlimpers link of this organisation. Requires <see cref="Permission.CanManageVlimpers"/>. Not scoped to this organisation.</summary>
    public bool CanManageVlimpers { get; }

    /// <summary>
    /// Whether the caller may register (and therefore see/manage the "Organen"
    /// tab for) at least one new body under this organisation. True for an
    /// unrestricted <see cref="Permission.CanManageBodies"/> holder (AlgemeenBeheerder,
    /// OrgaanBeheerder) or a <see cref="Role.DecentraalBeheerder"/> whose restricted
    /// grant covers this organisation (their own organisation or a child
    /// organisation in scope) — mirrors <see cref="RegisterBodyPolicy"/>.
    /// </summary>
    public bool CanManageBodies { get; }

    /// <summary>
    /// Whether the caller may view (but not necessarily manage) this
    /// organisation's KBO-koppeling. True when the caller holds the
    /// standalone read-only <see cref="Permission.CanViewOrganisationKbo"/>
    /// (granted to AlgemeenBeheerder/Developer and RegelgevingBeheerder —
    /// see <c>ui-permission-matrix.md</c>).
    /// </summary>
    public bool CanViewKbo { get; }

    /// <summary>
    /// Whether the caller may view (but not necessarily manage) this
    /// organisation's Vlimpers-koppeling. True when the caller holds the
    /// standalone read-only <see cref="Permission.CanViewOrganisationVlimpers"/>
    /// (granted to AlgemeenBeheerder/Developer and RegelgevingBeheerder).
    /// </summary>
    public bool CanViewVlimpers { get; }

    private OrganisationPermissions(
        bool canEdit,
        bool canDelete,
        bool canManageChildren,
        bool canManageContacts,
        bool canManageLocations,
        bool canManageBuildings,
        bool canManageFunctions,
        bool canManageCapacities,
        bool canViewFunctions,
        bool canViewCapacities,
        bool canManageClassifications,
        bool canManageFormalFrameworks,
        bool canManageKeys,
        bool canManageRelations,
        bool canManageLabels,
        bool canManageRegulations,
        bool canManageKbo,
        bool canManageVlimpers,
        bool canViewKbo,
        bool canViewVlimpers,
        bool canManageBodies)
    {
        CanEdit = canEdit;
        CanDelete = canDelete;
        CanManageChildren = canManageChildren;
        CanManageContacts = canManageContacts;
        CanManageLocations = canManageLocations;
        CanManageBuildings = canManageBuildings;
        CanManageFunctions = canManageFunctions;
        CanManageCapacities = canManageCapacities;
        CanViewFunctions = canViewFunctions;
        CanViewCapacities = canViewCapacities;
        CanManageClassifications = canManageClassifications;
        CanManageFormalFrameworks = canManageFormalFrameworks;
        CanManageKeys = canManageKeys;
        CanManageRelations = canManageRelations;
        CanManageLabels = canManageLabels;
        CanManageRegulations = canManageRegulations;
        CanManageKbo = canManageKbo;
        CanManageVlimpers = canManageVlimpers;
        CanViewKbo = canViewKbo;
        CanViewVlimpers = canViewVlimpers;
        CanManageBodies = canManageBodies;
    }

    public static OrganisationPermissions For(IUser user, string ovoNumber, bool isUnderVlimpersManagement)
    {
        var userContext = new UserContext(user);
        var organisationContext = new OrganisationContext.ByOvoNumber(ovoNumber);

        bool Satisfies(Permission permission, params IRestrictionContext[] contexts)
            => user.IsSatisfiedFor(permission, contexts);

        var canEditOrganisation =
            new OrganisationPolicy(Permission.CanManageOrganisation, ovoNumber, isUnderVlimpersManagement)
                .Check(user)
                .IsSuccessful
            || new OrganisationPolicy(
                    Permission.CanManageOrganisationInfoLimitedToVlimpers, ovoNumber, isUnderVlimpersManagement)
                .Check(user)
                .IsSuccessful
            || new OrganisationPolicy(
                    Permission.CanManageOrganisationInfoNotLimitedToVlimpers, ovoNumber, isUnderVlimpersManagement)
                .Check(user)
                .IsSuccessful;

        return new OrganisationPermissions(
            canEdit: canEditOrganisation,
            canDelete: new OrganisationPolicy(Permission.CanTerminateOrganisation, ovoNumber, isUnderVlimpersManagement).Check(user).IsSuccessful,
            canManageChildren: Satisfies(
                Permission.CanManageChildren,
                userContext,
                organisationContext,
                new VlimpersManagementContext(isUnderVlimpersManagement)),
            canManageContacts: Satisfies(Permission.CanManageContacts, userContext, organisationContext),
            canManageLocations: Satisfies(Permission.CanManageLocations, userContext, organisationContext),
            canManageBuildings: Satisfies(Permission.CanManageBuildings, userContext, organisationContext),
            canManageFunctions: Satisfies(Permission.CanManageFunctions, userContext, organisationContext),
            canManageCapacities: Satisfies(
                Permission.CanManageCapacities,
                userContext,
                organisationContext,
                new CapacityContext(isUnderVlimpersManagement, Array.Empty<Guid>())),
            canViewFunctions:
                Satisfies(Permission.CanManageFunctions, userContext, organisationContext)
                || Satisfies(Permission.CanViewOrganisationFunctions, userContext, organisationContext),
            canViewCapacities:
                Satisfies(
                    Permission.CanManageCapacities,
                    userContext,
                    organisationContext,
                    new CapacityContext(isUnderVlimpersManagement, Array.Empty<Guid>()))
                || Satisfies(Permission.CanViewOrganisationCapacities, userContext, organisationContext),
            canManageClassifications: Satisfies(
                Permission.CanManageOrganisationClassifications,
                userContext,
                organisationContext,
                new ClassificationTypeContext(Array.Empty<Guid>())),
            canManageFormalFrameworks: Satisfies(
                Permission.CanManageFormalFrameworks,
                userContext,
                organisationContext,
                new FormalFrameworkContext(isUnderVlimpersManagement, Array.Empty<Guid>())),
            canManageKeys: Satisfies(
                Permission.CanManageKeys,
                userContext,
                new KeyContext(isUnderVlimpersManagement, Array.Empty<Guid>())),
            canManageRelations: Satisfies(Permission.CanManageRelations, userContext, organisationContext),
            canManageLabels: Satisfies(
                Permission.CanManageLabels,
                userContext,
                organisationContext,
                new LabelContext(isUnderVlimpersManagement, Array.Empty<Guid>())),
            canManageRegulations: Satisfies(Permission.CanManageRegulations),
            canManageKbo: Satisfies(Permission.CanManageKbo),
            canManageVlimpers: Satisfies(Permission.CanManageVlimpers),
            canViewKbo: Satisfies(Permission.CanViewOrganisationKbo),
            canViewVlimpers: Satisfies(Permission.CanViewOrganisationVlimpers),
            canManageBodies: Satisfies(Permission.CanManageBodies, userContext, organisationContext));
    }
}
