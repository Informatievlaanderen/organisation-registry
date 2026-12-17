namespace OrganisationRegistry.UnitTests.Organisation;

using System;
using FluentAssertions;
using OrganisationRegistry.Api.Backoffice.Organisation.Location;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Restrictions;
using Tests.Shared;
using Xunit;

/// <summary>
/// isEditable on the location list follows LocationPolicy (CanManageLocations), like the add/update/delete handlers.
/// Unit level: in CI the persona tokens are Keycloak JWTs, which GET endpoints without an authorize attribute
/// don't authenticate, so an integration test can't see the decentraal user there.
/// </summary>
public class OrganisationLocationListQueryResultTests
{
    private const string OwnOvoNumber = "OVO000003";

    private static IUser Decentraalbeheerder
        => new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(OwnOvoNumber)
            .WithPermissions(
                PermissionSet.Of(
                    Permission.CanManageLocations.RestrictedTo(DecentraalOrganisationRestriction.Instance)))
            .Build();

    [Theory]
    [InlineData(OwnOvoNumber, true)]
    [InlineData("OVO999999", false)]
    public void IsEditableOnlyForOrganisationsInScope(string ovoNumber, bool expected)
        => new OrganisationLocationListQueryResult(
                Guid.NewGuid(), false, false, "Albert 1 laan 32, 1000 Brussel", null, null, null, ovoNumber, Decentraalbeheerder)
            .IsEditable.Should().Be(expected);
}
