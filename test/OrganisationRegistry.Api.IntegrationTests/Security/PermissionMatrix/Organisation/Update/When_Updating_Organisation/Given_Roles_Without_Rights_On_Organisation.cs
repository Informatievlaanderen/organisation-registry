namespace OrganisationRegistry.Api.IntegrationTests.Security.PermissionMatrix.Organisation.Update.When_Updating_Organisation;

using System;
using System.Net;
using System.Threading.Tasks;
using AutoFixture;
using FluentAssertions;
using OrganisationRegistry.Api.Backoffice.Organisation.Detail;
using Xunit;

/// <summary>
/// Rollen zonder rechten op deze organisatie (een nieuwe organisatie, niet onder
/// Vlimpersbeheer en niet de eigen organisatie) mogen de organisatiegegevens niet
/// aanpassen en krijgen 403 terug. Voor VlimpersBeheerder en DecentraalBeheerder komt die 403 uit
/// het domein (<c>OrganisationInfoPolicy</c>), voor de andere rollen al uit het endpoint.
/// </summary>
[Collection(ApiTestsCollection.Name)]
public class Given_Roles_Without_Rights_On_Organisation
{
    private readonly ApiFixture _apiFixture;

    public Given_Roles_Without_Rights_On_Organisation(ApiFixture apiFixture)
    {
        _apiFixture = apiFixture;
    }

    [Theory]
    [InlineData(ApiFixture.Backoffice.Regelgevingbeheerder)]
    [InlineData(ApiFixture.Backoffice.Orgaanbeheerder)]
    [InlineData(ApiFixture.Backoffice.Orafinbeheerder)]
    [InlineData(ApiFixture.Backoffice.Vlimpersbeheerder)]
    [InlineData(ApiFixture.Backoffice.Decentraalbeheerder)]
    [InlineData(ApiFixture.Backoffice.VoMedewerker)]
    public async Task Then_Returns_Forbidden(string role)
    {
        using var client = await _apiFixture.CreateDynamicClient(role);

        var organisationId = _apiFixture.Fixture.Create<Guid>();
        await _apiFixture.Create.Organisation(organisationId, _apiFixture.Fixture.Create<string>());

        using var response = await ApiFixture.Put(
            client,
            $"/v1/organisations/{organisationId}",
            new UpdateOrganisationInfoRequest
            {
                Name = _apiFixture.Fixture.Create<string>(),
                ShortName = _apiFixture.Fixture.Create<string>(),
                ShowOnVlaamseOverheidSites = false,
                ValidFrom = null,
                ValidTo = null,
            });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
