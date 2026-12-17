namespace OrganisationRegistry.UnitTests.Authorization;

using System;
using System.Collections.Generic;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Restrictions;
using Tests.Shared;
using Tests.Shared.Stubs;
using Xunit;

[Collection("PermissionMapThrottleState")]
public class RolePermissionMapTests
{
    public RolePermissionMapTests() => RolePermissionMap.ResetThrottleState();

    [Theory]
    [InlineData(Role.AlgemeenBeheerder, Permission.CanReadConfiguration)]
    [InlineData(Role.AlgemeenBeheerder, Permission.CanManageLabels)]
    //[InlineData(Role.VlimpersBeheerder, Permission.CanManageVlimpers)] TODO vlimpers cannot edit themselves?
    [InlineData(Role.OrgaanBeheerder, Permission.CanManageBodies)]
    [InlineData(Role.RegelgevingBeheerder, Permission.CanManageRegulations)]
    [InlineData(Role.Orafin, Permission.CanReadOrafin)]
    [InlineData(Role.Developer, Permission.CanReadConfiguration)]
    [InlineData(Role.Developer, Permission.CanManageLabels)]
    [InlineData(Role.AutomatedTask, Permission.CanRunScheduledJobs)]
    public void Every_role_maps_to_a_non_empty_permission_set_containing_expected_permission(
        Role role, Permission expected)
    {
        var set = RolePermissionMap.For(role);
        set.Count.Should().BeGreaterThan(0);
        set.Contains(expected).Should().BeTrue();
    }

    [Theory]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    [InlineData(Role.Orafin)]
    [InlineData(Role.AutomatedTask)]
    [InlineData(Role.VlimpersBeheerder)]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    public void Roles_without_unrestricted_label_management_do_not_grant_CanManageLabels(Role role)
    {
        // VlimpersBeheerder and DecentraalBeheerder only receive CanManageLabels
        // as a data-driven restricted grant via the config-aware overload; the static map
        // must not grant it unrestricted.
        RolePermissionMap.For(role).Should().NotContain(Permission.CanManageLabels);
    }

    [Theory]
    [InlineData(Permission.CanManageFunctions)]
    [InlineData(Permission.CanManageLocations)]
    [InlineData(Permission.CanManageBuildings)]
    [InlineData(Permission.CanManageRelations)]
    public void DecentraalBeheerder_does_not_grant_organisation_scoped_permissions_unrestricted(
        Permission permission)
    {
        // These are only granted as data-driven restricted grants (own / child
        // organisation) via the config-aware overload; the static map must not
        // grant them unrestricted (which would allow editing any organisation).
        RolePermissionMap.For(Role.DecentraalBeheerder).Contains(permission).Should().BeFalse();
    }

    [Theory]
    [InlineData(Permission.CanManageFunctions)]
    [InlineData(Permission.CanManageLocations)]
    [InlineData(Permission.CanManageBuildings)]
    [InlineData(Permission.CanManageRelations)]
    public void For_config_DecentraalBeheerder_grants_organisation_scoped_permissions_restricted_to_own_organisation(
        Permission permission)
    {
        var ownOvoNumber = "OVO123456";
        var otherOvoNumber = "OVO654321";
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(ownOvoNumber)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        set.IsSatisfiedFor(
                permission,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ownOvoNumber))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                permission,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(otherOvoNumber))
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Role.AlgemeenBeheerder)]
    [InlineData(Role.Developer)]
    public void Grants_CanTerminateOrganisation(Role role)
        => RolePermissionMap.For(role).Should().Contain(Permission.CanTerminateOrganisation);

    [Theory]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    [InlineData(Role.Orafin)]
    [InlineData(Role.AutomatedTask)]
    public void Does_not_grant_CanTerminateOrganisation(Role role)
    {
        // The static map only holds the unrestricted grant (AlgemeenBeheerder/Developer).
        // VlimpersBeheerder gets a restricted grant from the config-aware overload only
        // (see the tests below); DecentraalBeheerder never gets one.
        RolePermissionMap.For(role).Should().NotContain(Permission.CanTerminateOrganisation);
    }

    [Fact]
    public void Static_For_VlimpersBeheerder_does_not_grant_CanTerminateOrganisation()
    {
        // Regression guard: the static map must not grant unrestricted
        // CanTerminateOrganisation to VlimpersBeheerder — that grant is only added by the
        // config-aware overload, restricted to organisations under Vlimpers management.
        RolePermissionMap.For(Role.VlimpersBeheerder)
            .Should().NotContain(Permission.CanTerminateOrganisation);
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_CanTerminateOrganisation_only_for_vlimpers_managed_organisations()
    {
        var config = new OrganisationRegistryConfigurationStub();

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanTerminateOrganisation,
                new VlimpersManagementContext(IsUnderVlimpersManagement: true))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanTerminateOrganisation,
                new VlimpersManagementContext(IsUnderVlimpersManagement: false))
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    public void For_config_does_not_grant_CanTerminateOrganisation(Role role)
        => RolePermissionMap.For(new[] { role }, new OrganisationRegistryConfigurationStub())
            .Contains(Permission.CanTerminateOrganisation)
            .Should().BeFalse();

    [Theory]
    [InlineData(Role.AlgemeenBeheerder)]
    [InlineData(Role.Developer)]
    public void Grants_CanManageOrganisationInfoLimitedToVlimpers_unrestricted(Role role)
        => RolePermissionMap.For(role).Contains(Permission.CanManageOrganisationInfoLimitedToVlimpers)
            .Should().BeTrue();

    [Fact]
    public void DecentraalBeheerder_never_grants_CanManageOrganisationInfoLimitedToVlimpers()
    {
        // The four Vlimpers-reserved fields (formele naam, formele korte naam,
        // lidwoord, operationele geldigheid) must never be reachable by
        // DecentraalBeheerder, unlike CanManageOrganisationInfoNotLimitedToVlimpers
        // (which it holds restricted to its own organisation).
        var config = new OrganisationRegistryConfigurationStub();

        RolePermissionMap.For(Role.DecentraalBeheerder)
            .Contains(Permission.CanManageOrganisationInfoLimitedToVlimpers)
            .Should().BeFalse();

        RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config)
            .Contains(Permission.CanManageOrganisationInfoLimitedToVlimpers)
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_CanManageOrganisationInfoLimitedToVlimpers_restricted_to_organisations_under_vlimpers_management()
    {
        var ovoNumber = "OVO123456";
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(Role.VlimpersBeheerder)
            .AddOrganisations(ovoNumber)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoLimitedToVlimpers,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ovoNumber),
                new VlimpersManagementContext(true))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoLimitedToVlimpers,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ovoNumber),
                new VlimpersManagementContext(false))
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Role.AlgemeenBeheerder)]
    [InlineData(Role.Developer)]
    public void Grants_CanManageOrganisation_unrestricted(Role role)
        => RolePermissionMap.For(role).Should().Contain(Permission.CanManageOrganisation);

    [Theory]
    [InlineData(Role.VlimpersBeheerder)]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    public void Non_admin_roles_never_grant_CanManageOrganisation(Role role)
    {
        // The general PUT /organisations/{id} endpoint (all fields, incl. the
        // four Vlimpers-reserved ones) is now exclusively for
        // AlgemeenBeheerder/Developer. VlimpersBeheerder and
        // DecentraalBeheerder use the split
        // CanManageOrganisationInfoLimitedToVlimpers /
        // CanManageOrganisationInfoNotLimitedToVlimpers permissions instead.
        var config = new OrganisationRegistryConfigurationStub();

        RolePermissionMap.For(role).Should().NotContain(Permission.CanManageOrganisation);

        RolePermissionMap.For(new[] { role }, config)
            .Contains(Permission.CanManageOrganisation)
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Role.AlgemeenBeheerder)]
    [InlineData(Role.Developer)]
    public void Grants_CanManageOrganisationInfoNotLimitedToVlimpers_unrestricted(Role role)
        => RolePermissionMap.For(role).Contains(Permission.CanManageOrganisationInfoNotLimitedToVlimpers)
            .Should().BeTrue();

    [Fact]
    public void VlimpersBeheerder_never_grants_CanManageOrganisationInfoNotLimitedToVlimpers()
    {
        var config = new OrganisationRegistryConfigurationStub();

        RolePermissionMap.For(Role.VlimpersBeheerder)
            .Contains(Permission.CanManageOrganisationInfoNotLimitedToVlimpers)
            .Should().BeFalse();

        RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config)
            .Contains(Permission.CanManageOrganisationInfoNotLimitedToVlimpers)
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_DecentraalBeheerder_grants_CanManageOrganisationInfoNotLimitedToVlimpers_restricted_to_own_organisation()
    {
        var ownOvoNumber = "OVO123456";
        var otherOvoNumber = "OVO654321";
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(ownOvoNumber)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        // Granted for the own organisation, regardless of Vlimpers-management
        // status: these fields are never Vlimpers-reserved.
        set.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ownOvoNumber),
                new VlimpersManagementContext(true))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ownOvoNumber),
                new VlimpersManagementContext(false))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(otherOvoNumber),
                new VlimpersManagementContext(false))
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Permission.CanManageBodies)]
    [InlineData(Permission.BodiesCanManageContacts)]
    [InlineData(Permission.BodiesCanManageSeats)]
    [InlineData(Permission.BodiesCanManageMandates)]
    [InlineData(Permission.BodiesCanManageLifecycles)]
    [InlineData(Permission.BodiesCanManageOrganisations)]
    [InlineData(Permission.BodiesCanManageClassifications)]
    [InlineData(Permission.BodiesCanManageFormalFrameworks)]
    public void DecentraalBeheerder_does_not_grant_body_permissions_unrestricted(Permission permission)
    {
        // Body management is only granted as a data-driven restricted grant (own /
        // child organisation body) via the config-aware overload; the static map
        // must not grant it unrestricted (which would allow managing any body).
        RolePermissionMap.For(Role.DecentraalBeheerder).Contains(permission).Should().BeFalse();
    }

    [Theory]
    [InlineData(Permission.CanManageBodies)]
    [InlineData(Permission.BodiesCanManageContacts)]
    [InlineData(Permission.BodiesCanManageSeats)]
    [InlineData(Permission.BodiesCanManageMandates)]
    [InlineData(Permission.BodiesCanManageLifecycles)]
    [InlineData(Permission.BodiesCanManageOrganisations)]
    [InlineData(Permission.BodiesCanManageClassifications)]
    [InlineData(Permission.BodiesCanManageFormalFrameworks)]
    public void For_config_DecentraalBeheerder_grants_body_permissions_restricted_to_own_body(
        Permission permission)
    {
        var ownBodyId = Guid.NewGuid();
        var otherBodyId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddBodies(ownBodyId)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        set.IsSatisfiedFor(
                permission,
                new UserContext(user),
                new BodyContext(ownBodyId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                permission,
                new UserContext(user),
                new BodyContext(otherBodyId))
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_DecentraalBeheerder_never_grants_body_mep()
    {
        var ownBodyId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddBodies(ownBodyId)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        set.Should().NotContain(Permission.BodiesCanManageMep);
        set.IsSatisfiedFor(
                Permission.BodiesCanManageMep,
                new UserContext(user),
                new BodyContext(ownBodyId))
            .Should().BeFalse();
    }

    [Fact]
    public void Developer_is_AlgemeenBeheerder_superset_by_CanRunScheduledJobs_DelegationsCreate_and_CanAssignManualIdentifiers()
    {
        // Developer intentionally has all AlgemeenBeheerder permissions PLUS CanRunScheduledJobs
        // (preserves current Developer access to /backoffice/tasks after T026a conversion) PLUS
        // DelegationsCreate (internal-only, tooling capability not granted to AlgemeenBeheerder —
        // there is no Create on delegations, see ui-permission-matrix.md) PLUS
        // CanAssignManualIdentifiers (tooling: seed/fixtures need deterministic OVO/body numbers).
        var ab = RolePermissionMap.For(Role.AlgemeenBeheerder);
        var dev = RolePermissionMap.For(Role.Developer);

        ((object)dev).Should().Be(
            ab.Union(PermissionSet.Of(
                Permission.CanRunScheduledJobs,
                Permission.DelegationsCreate,
                Permission.CanAssignManualIdentifiers)));
    }

    [Fact]
    public void AlgemeenBeheerder_does_not_grant_orafin_or_info_or_scheduled()
    {
        var set = RolePermissionMap.For(Role.AlgemeenBeheerder);
        set.Should().NotContain(Permission.CanReadOrafin);
        set.Should().NotContain(Permission.CanReadInfoEndpoints);
        set.Should().NotContain(Permission.CanRunScheduledJobs);
    }

    [Theory]
    [InlineData(Role.VlimpersBeheerder)]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    [InlineData(Role.Orafin)]
    [InlineData(Role.AutomatedTask)]
    public void Non_admin_roles_do_not_grant_CanReadConfiguration(Role role)
    {
        RolePermissionMap.For(role).Should().NotContain(Permission.CanReadConfiguration);
    }

    [Theory]
    [InlineData(Role.AlgemeenBeheerder)]
    [InlineData(Role.Developer)]
    public void AlgemeenBeheerder_and_Developer_grant_System(Role role)
    {
        // Statistieken/Events/Stopgezet-in-KBO are gated by a single, coarse-grained
        // System permission (see ui-permission-matrix.md) — no per-screen split.
        RolePermissionMap.For(role).Should().Contain(Permission.System);
    }

    [Theory]
    [InlineData(Role.VlimpersBeheerder)]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    [InlineData(Role.Orafin)]
    [InlineData(Role.AutomatedTask)]
    public void Non_admin_roles_do_not_grant_System(Role role)
    {
        RolePermissionMap.For(role).Should().NotContain(Permission.System);
    }

    [Theory]
    [InlineData(Role.AlgemeenBeheerder)]
    [InlineData(Role.Developer)]
    public void AlgemeenBeheerder_and_Developer_grant_CanImport_unrestricted(Role role)
    {
        // Importeren (imports) is gated by Permission.CanImport; AlgemeenBeheerder and
        // Developer hold it unrestricted (any organisation) — see ui-permission-matrix.md.
        RolePermissionMap.For(role).Should().Contain(Permission.CanImport);
    }

    [Fact]
    public void Static_For_VlimpersBeheerder_does_not_grant_CanImport()
    {
        // Regression guard: the static map must not grant unrestricted CanImport to
        // VlimpersBeheerder — that grant is only added by the config-aware overload,
        // restricted to organisations under Vlimpers management (see ImportPolicy).
        RolePermissionMap.For(Role.VlimpersBeheerder)
            .Should().NotContain(Permission.CanImport);
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_CanImport_only_for_vlimpers_managed_organisations()
    {
        var config = new OrganisationRegistryConfigurationStub();

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanImport,
                new VlimpersManagementContext(IsUnderVlimpersManagement: true))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanImport,
                new VlimpersManagementContext(IsUnderVlimpersManagement: false))
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    [InlineData(Role.Orafin)]
    [InlineData(Role.AutomatedTask)]
    public void Non_admin_non_vlimpers_roles_do_not_grant_CanImport(Role role)
    {
        RolePermissionMap.For(role).Should().NotContain(Permission.CanImport);
    }

    [Fact]
    public void For_roles_unions_all_permissions()
    {
        var union = RolePermissionMap.For(new[] { Role.Orafin, Role.OrgaanBeheerder });

        union.Should().Contain(Permission.CanReadOrafin);
        union.Should().Contain(Permission.CanManageBodies);
    }

    [Fact]
    public void For_roles_null_returns_Empty()
    {
        RolePermissionMap.For((IEnumerable<Role>?)null).Should().BeSameAs(PermissionSet.Empty);
    }

    [Fact]
    public void For_roles_empty_returns_Empty()
    {
        RolePermissionMap.For(Array.Empty<Role>()).Should().BeSameAs(PermissionSet.Empty);
    }

    [Fact]
    public void Unknown_role_fails_closed_and_logs_once()
    {
        var unknown = (Role)9999;
        var logger = new Mock<ILogger>();

        var first = RolePermissionMap.For(unknown, logger.Object);
        var second = RolePermissionMap.For(unknown, logger.Object);

        first.Should().BeSameAs(PermissionSet.Empty);
        second.Should().BeSameAs(PermissionSet.Empty);

        logger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void Unknown_role_without_logger_still_returns_Empty()
    {
        RolePermissionMap.For((Role)8888).Should().BeSameAs(PermissionSet.Empty);
    }

    [Fact]
    public void ResetThrottleState_allows_warning_to_fire_again()
    {
        var unknown = (Role)7777;
        var logger = new Mock<ILogger>();

        RolePermissionMap.For(unknown, logger.Object);
        RolePermissionMap.ResetThrottleState();
        RolePermissionMap.For(unknown, logger.Object);

        logger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Exactly(2));
    }

    [Fact]
    public void Static_For_VlimpersBeheerder_does_not_grant_CanManageKeys()
    {
        // Regression guard: the static map must not grant unrestricted CanManageKeys
        // to VlimpersBeheerder — that grant is only added by the config-aware overload
        // (data-driven, restricted to Vlimpers-allowed keytypes on Vlimpers-managed orgs).
        RolePermissionMap.For(Role.VlimpersBeheerder)
            .Should().NotContain(Permission.CanManageKeys);
    }

    [Fact]
    public void For_config_null_roles_returns_Empty()
    {
        var config = new OrganisationRegistryConfigurationStub();

        RolePermissionMap.For((IEnumerable<Role>?)null, config)
            .Should().BeSameAs(PermissionSet.Empty);
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_restricted_CanManageKeys()
    {
        var allowedKeyType = Guid.NewGuid();
        var otherKeyType = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).KeyIdsAllowedForVlimpers
            = new[] { allowedKeyType };

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageKeys,
                new KeyContext(isUnderVlimpersManagement: true, allowedKeyType))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageKeys,
                new KeyContext(isUnderVlimpersManagement: true, otherKeyType))
            .Should().BeFalse();

        set.IsSatisfiedFor(
                Permission.CanManageKeys,
                new KeyContext(isUnderVlimpersManagement: false, allowedKeyType))
            .Should().BeFalse();
    }

    [Fact]
    public void Static_For_VlimpersBeheerder_does_not_grant_CanManageChildren()
    {
        // Regression guard: the static map must not grant unrestricted
        // CanManageChildren to VlimpersBeheerder — that grant is only added by the
        // config-aware overload, restricted to organisations under Vlimpers management.
        RolePermissionMap.For(Role.VlimpersBeheerder)
            .Should().NotContain(Permission.CanManageChildren);
    }

    [Fact]
    public void Static_For_DecentraalBeheerder_does_not_grant_CanManageChildren()
    {
        // Only granted as a data-driven restricted grant (own organisation, not under
        // Vlimpers management) via the config-aware overload.
        RolePermissionMap.For(Role.DecentraalBeheerder)
            .Should().NotContain(Permission.CanManageChildren);
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_CanManageChildren_only_for_vlimpers_managed_organisations()
    {
        var config = new OrganisationRegistryConfigurationStub();

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageChildren,
                new VlimpersManagementContext(IsUnderVlimpersManagement: true))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageChildren,
                new VlimpersManagementContext(IsUnderVlimpersManagement: false))
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(Role.DecentraalBeheerder, Permission.CanManageChildren)]
    [InlineData(Role.DecentraalBeheerder, Permission.CanManageParent)]
    [InlineData(Role.VoDecentraalBeheerder, Permission.CanManageChildren)]
    [InlineData(Role.VoDecentraalBeheerder, Permission.CanManageParent)]
    public void For_config_DecentraalBeheerder_grants_parent_child_structure_only_for_own_organisation_not_under_vlimpers(
        Role role,
        Permission permission)
    {
        var ownOvoNumber = "OVO123456";
        var otherOvoNumber = "OVO654321";
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(role)
            .AddOrganisations(ownOvoNumber)
            .Build();

        var set = RolePermissionMap.For(new[] { role }, config);

        bool IsSatisfiedFor(string ovoNumber, bool isUnderVlimpersManagement)
            => set.IsSatisfiedFor(
                permission,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ovoNumber),
                new VlimpersManagementContext(isUnderVlimpersManagement));

        // Own organisation, not under Vlimpers management -> allowed.
        IsSatisfiedFor(ownOvoNumber, isUnderVlimpersManagement: false).Should().BeTrue();

        // Own organisation under Vlimpers management -> VlimpersBeheerder only, as before role-based authz.
        IsSatisfiedFor(ownOvoNumber, isUnderVlimpersManagement: true).Should().BeFalse();

        // Other organisation -> outside scope.
        IsSatisfiedFor(otherOvoNumber, isUnderVlimpersManagement: false).Should().BeFalse();
    }


    [Fact]
    public void For_config_unions_across_roles_and_unrestricted_absorbs_restricted()
    {
        var allowedKeyType = Guid.NewGuid();
        var otherKeyType = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).KeyIdsAllowedForVlimpers
            = new[] { allowedKeyType };

        var set = RolePermissionMap.For(
            new[] { Role.VlimpersBeheerder, Role.AlgemeenBeheerder },
            config);

        // AlgemeenBeheerder holds unrestricted CanManageKeys; must absorb the
        // VlimpersBeheerder restricted grant regardless of context.
        set.IsSatisfiedFor(
                Permission.CanManageKeys,
                new KeyContext(isUnderVlimpersManagement: false, otherKeyType))
            .Should().BeTrue();
    }

    [Fact]
    public void For_config_non_vlimpers_role_matches_static_For()
    {
        var config = new OrganisationRegistryConfigurationStub();

        var staticSet = RolePermissionMap.For(Role.Orafin);
        var configSet = RolePermissionMap.For(new[] { Role.Orafin }, config);

        ((object)configSet).Should().Be(staticSet);
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_restricted_CanManageFormalFrameworks()
    {
        var vlimpersFormalFrameworkId = Guid.NewGuid();
        var otherFormalFrameworkId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).FormalFrameworkIdsOwnedByVlimpers
            = new[] { vlimpersFormalFrameworkId };

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new FormalFrameworkContext(isUnderVlimpersManagement: true, vlimpersFormalFrameworkId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new FormalFrameworkContext(isUnderVlimpersManagement: true, otherFormalFrameworkId))
            .Should().BeFalse();

        // Regression: without the organisation under Vlimpers management, the
        // grant must not apply even for a Vlimpers-owned formal framework id.
        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new FormalFrameworkContext(isUnderVlimpersManagement: false, vlimpersFormalFrameworkId))
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_DecentraalBeheerder_grants_restricted_CanManageFormalFrameworks()
    {
        var ovoNumber = "OVO123456";
        var vlimpersFormalFrameworkId = Guid.NewGuid();
        var otherFormalFrameworkId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).FormalFrameworkIdsOwnedByVlimpers
            = new[] { vlimpersFormalFrameworkId };

        var user = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(ovoNumber)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ovoNumber),
                new FormalFrameworkContext(false, otherFormalFrameworkId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ovoNumber),
                new FormalFrameworkContext(false, vlimpersFormalFrameworkId))
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_RegelgevingBeheerder_grants_restricted_CanManageFormalFrameworks()
    {
        var regelgevingDbFormalFrameworkId = Guid.NewGuid();
        var otherFormalFrameworkId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).FormalFrameworkIdsOwnedByRegelgevingDbBeheerder
            = new[] { regelgevingDbFormalFrameworkId };

        var set = RolePermissionMap.For(new[] { Role.RegelgevingBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new FormalFrameworkContext(false, regelgevingDbFormalFrameworkId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageFormalFrameworks,
                new FormalFrameworkContext(false, otherFormalFrameworkId))
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_RegelgevingBeheerder_grants_restricted_CanManageCapacities()
    {
        var regelgevingDbCapacityId = Guid.NewGuid();
        var otherCapacityId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).CapacityIdsOwnedByRegelgevingDbBeheerder
            = new[] { regelgevingDbCapacityId };

        var set = RolePermissionMap.For(new[] { Role.RegelgevingBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageCapacities,
                new CapacityContext(false, regelgevingDbCapacityId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageCapacities,
                new CapacityContext(false, otherCapacityId))
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_VlimpersBeheerder_grants_restricted_CanManageCapacities()
    {
        var vlimpersCapacityId = Guid.NewGuid();
        var otherCapacityId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).CapacityIdsAllowedForVlimpers
            = new[] { vlimpersCapacityId };

        var set = RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageCapacities,
                new CapacityContext(isUnderVlimpersManagement: true, vlimpersCapacityId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageCapacities,
                new CapacityContext(isUnderVlimpersManagement: true, otherCapacityId))
            .Should().BeFalse();

        // Regression: without the organisation under Vlimpers management, the
        // grant must not apply even for a Vlimpers-allowed capacity id.
        set.IsSatisfiedFor(
                Permission.CanManageCapacities,
                new CapacityContext(isUnderVlimpersManagement: false, vlimpersCapacityId))
            .Should().BeFalse();
    }

    [Fact]
    public void For_config_RegelgevingBeheerder_grants_restricted_CanManageOrganisationClassifications()
    {
        var regelgevingDbClassificationTypeId = Guid.NewGuid();
        var otherClassificationTypeId = Guid.NewGuid();
        var config = new OrganisationRegistryConfigurationStub();
        ((AuthorizationConfigurationStub)config.Authorization).OrganisationClassificationTypeIdsOwnedByRegelgevingDbBeheerder
            = new[] { regelgevingDbClassificationTypeId };

        var set = RolePermissionMap.For(new[] { Role.RegelgevingBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageOrganisationClassifications,
                new ClassificationTypeContext(regelgevingDbClassificationTypeId))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageOrganisationClassifications,
                new ClassificationTypeContext(otherClassificationTypeId))
            .Should().BeFalse();
    }

    [Fact]
    public void AlgemeenBeheerder_grants_DelegationsRead_Write_Delete_but_not_Create()
    {
        // AlgemeenBeheerder can read, update and delete delegations, but there is no
        // Create on delegations for this role (see ui-permission-matrix.md).
        var set = RolePermissionMap.For(Role.AlgemeenBeheerder);

        set.Should().Contain(Permission.DelegationsRead);
        set.Should().Contain(Permission.DelegationsWrite);
        set.Should().Contain(Permission.DelegationsDelete);
        set.Should().NotContain(Permission.DelegationsCreate);
    }

    [Fact]
    public void Developer_grants_DelegationsRead_Write_Delete_and_Create()
    {
        // Developer is the only role that may create delegation assignments
        // (internal/tooling capability, not exposed via /v1/me).
        var set = RolePermissionMap.For(Role.Developer);

        set.Should().Contain(Permission.DelegationsRead);
        set.Should().Contain(Permission.DelegationsWrite);
        set.Should().Contain(Permission.DelegationsDelete);
        set.Should().Contain(Permission.DelegationsCreate);
    }

    [Theory]
    [InlineData(Role.VlimpersBeheerder)]
    [InlineData(Role.DecentraalBeheerder)]
    [InlineData(Role.VoDecentraalBeheerder)]
    [InlineData(Role.OrgaanBeheerder)]
    [InlineData(Role.RegelgevingBeheerder)]
    [InlineData(Role.Orafin)]
    [InlineData(Role.AutomatedTask)]
    public void Non_admin_roles_do_not_grant_any_Delegations_permission(Role role)
    {
        var set = RolePermissionMap.For(role);

        set.Should().NotContain(Permission.DelegationsRead);
        set.Should().NotContain(Permission.DelegationsWrite);
        set.Should().NotContain(Permission.DelegationsDelete);
        set.Should().NotContain(Permission.DelegationsCreate);
    }

    // -----------------------------------------------------------------------
    // VoDecentraalBeheerder
    // -----------------------------------------------------------------------

    [Fact]
    public void VoDecentraalBeheerder_has_same_static_view_permissions_as_DecentraalBeheerder()
    {
        var voSet = RolePermissionMap.For(Role.VoDecentraalBeheerder);
        var decentraalSet = RolePermissionMap.For(Role.DecentraalBeheerder);

        // Both have the same read-only view permissions.
        voSet.Should().Contain(Permission.CanViewOrganisationFunctions);
        voSet.Should().Contain(Permission.CanViewOrganisationCapacities);
        voSet.Should().Contain(Permission.PeopleFunctionsRead);
        voSet.Should().Contain(Permission.PeopleCapacitiesRead);
        voSet.Should().BeEquivalentTo(decentraalSet);
    }

    [Fact]
    public void VoDecentraalBeheerder_has_same_restricted_grants_as_DecentraalBeheerder()
    {
        var ownOvoNumber = "OVO123456";
        var config = new OrganisationRegistryConfigurationStub();

        var voUser = new UserBuilder()
            .AddRoles(Role.VoDecentraalBeheerder)
            .AddOrganisations(ownOvoNumber)
            .Build();

        var decentraalUser = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(ownOvoNumber)
            .Build();

        var voSet = RolePermissionMap.For(new[] { Role.VoDecentraalBeheerder }, config);
        var decentraalSet = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        // The restricted grants for both roles should be equivalent on the
        // user's own organisation.
        voSet.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                new UserContext(voUser),
                new OrganisationContext.ByOvoNumber(ownOvoNumber))
            .Should().BeTrue();

        decentraalSet.IsSatisfiedFor(
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                new UserContext(decentraalUser),
                new OrganisationContext.ByOvoNumber(ownOvoNumber))
            .Should().BeTrue();

        // CanManageContacts is the one exception: DecentraalBeheerder holds it
        // for their own organisation, VoDecentraalBeheerder never does.
        voSet.IsSatisfiedFor(
                Permission.CanManageContacts,
                new UserContext(voUser),
                new OrganisationContext.ByOvoNumber(ownOvoNumber))
            .Should().BeFalse();

        decentraalSet.IsSatisfiedFor(
                Permission.CanManageContacts,
                new UserContext(decentraalUser),
                new OrganisationContext.ByOvoNumber(ownOvoNumber))
            .Should().BeTrue();
    }

    [Fact]
    public void For_config_DecentraalBeheerder_grants_CanManageContacts_only_for_own_organisation_regardless_of_vlimpers()
    {
        var ownOvoNumber = "OVO123456";
        var otherOvoNumber = "OVO654321";
        var config = new OrganisationRegistryConfigurationStub();

        var user = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(ownOvoNumber)
            .Build();

        var set = RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, config);

        set.IsSatisfiedFor(
                Permission.CanManageContacts,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(ownOvoNumber),
                new VlimpersManagementContext(IsUnderVlimpersManagement: true))
            .Should().BeTrue();

        set.IsSatisfiedFor(
                Permission.CanManageContacts,
                new UserContext(user),
                new OrganisationContext.ByOvoNumber(otherOvoNumber))
            .Should().BeFalse();
    }

    [Fact]
    public void VoDecentraalBeheerder_cannot_manage_organisation_contacts()
    {
        var set = RolePermissionMap.For(Role.VoDecentraalBeheerder);

        set.Should().NotContain(Permission.CanManageContacts);
    }
}
