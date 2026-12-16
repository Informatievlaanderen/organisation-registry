namespace OrganisationRegistry.Api.IntegrationTests.Security.PermissionMatrix.Organisation.Update.When_Updating_Organisation;

using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AutoFixture;
using FluentAssertions;
using OrganisationRegistry.Api.Backoffice.Organisation.Detail;
using OrganisationRegistry.Api.Backoffice.Vlimpers;
using OrganisationRegistry.Infrastructure.Authorization;
using Xunit;

/// <summary>
/// Matrixrij <b>Organisatie</b> — organisatiegegevens aanpassen via <c>PUT /v1/organisations/{id}</c> —
/// voor <see cref="Role.VlimpersBeheerder" />: enkel de Vlimpers-velden (naam, korte naam, lidwoord,
/// geldigheid, operationele geldigheid) en enkel op een organisatie onder Vlimpersbeheer. Wijzigingen
/// aan de overige velden worden (voorlopig) stil genegeerd.
/// </summary>
[Collection(ApiTestsCollection.Name)]
public class Given_Vlimpersbeheerder
{
    private readonly ApiFixture _apiFixture;

    public Given_Vlimpersbeheerder(ApiFixture apiFixture)
    {
        _apiFixture = apiFixture;
    }

    [Fact]
    public async Task For_VlimpersManagedOrganisation_Then_Updates_Only_The_Vlimpers_Fields()
    {
        var organisationId = await CreateVlimpersManagedOrganisation();
        var currentDescription = (await GetOrganisation(organisationId)).GetProperty("description").GetString();
        using var client = await _apiFixture.CreateBackofficeUserClientFor(ApiFixture.Backoffice.Vlimpersbeheerder);
        var newName = _apiFixture.Fixture.Create<string>();

        using var response = await UpdateOrganisation(client, organisationId, newName, _apiFixture.Fixture.Create<string>());

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var organisation = await GetOrganisation(organisationId);
        organisation.GetProperty("name").GetString().Should().Be(newName);
        organisation.GetProperty("description").GetString().Should().Be(currentDescription);
    }

    [Fact]
    public async Task For_OrganisationNotUnderVlimpersManagement_Then_Returns_Forbidden()
    {
        var organisationId = await CreateOrganisation();
        using var client = await _apiFixture.CreateBackofficeUserClientFor(ApiFixture.Backoffice.Vlimpersbeheerder);

        using var response = await UpdateOrganisation(client, organisationId, _apiFixture.Fixture.Create<string>(), null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<Guid> CreateOrganisation()
    {
        var organisationId = _apiFixture.Fixture.Create<Guid>();
        await _apiFixture.Create.Organisation(organisationId, _apiFixture.Fixture.Create<string>());
        return organisationId;
    }

    private async Task<Guid> CreateVlimpersManagedOrganisation()
    {
        var organisationId = await CreateOrganisation();

        using var algemeenbeheerderClient = await _apiFixture.CreateAlgemeenbeheerderClient();
        using var response = await ApiFixture.Patch(
            algemeenbeheerderClient,
            $"/v1/organisations/{organisationId}/vlimpers",
            new VlimpersRequest { VlimpersManagement = true });
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        return organisationId;
    }

    private async Task<JsonElement> GetOrganisation(Guid organisationId)
    {
        using var client = await _apiFixture.CreateAlgemeenbeheerderClient();
        using var response = await ApiFixture.Get(client, $"/v1/organisations/{organisationId}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone();
    }

    private static async Task<HttpResponseMessage> UpdateOrganisation(HttpClient client, Guid organisationId, string name, string? description)
        => await ApiFixture.Put(
            client,
            $"/v1/organisations/{organisationId}",
            new UpdateOrganisationInfoRequest
            {
                Name = name,
                Description = description,
                ShowOnVlaamseOverheidSites = false,
            });
}
