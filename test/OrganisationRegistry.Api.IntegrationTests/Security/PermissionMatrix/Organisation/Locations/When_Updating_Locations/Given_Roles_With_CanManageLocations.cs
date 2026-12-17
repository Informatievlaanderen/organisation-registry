namespace OrganisationRegistry.Api.IntegrationTests.Security.PermissionMatrix.Organisation.Locations.When_Updating_Locations;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AutoFixture;
using FluentAssertions;
using OrganisationRegistry.Api.Backoffice.Organisation.Location;
using Xunit;

[Collection(ApiTestsCollection.Name)]
public class Given_Roles_With_CanManageLocations
{
    private readonly ApiFixture _apiFixture;

    public Given_Roles_With_CanManageLocations(ApiFixture apiFixture)
    {
        _apiFixture = apiFixture;
    }

    [Fact]
    public async Task For_Algemeenbeheerder_Then_Returns_OK()
    {
        var client = await _apiFixture.CreateAlgemeenbeheerderClient();

        var organisationId = _apiFixture.Fixture.Create<Guid>();
        await _apiFixture.Create.Organisation(organisationId, _apiFixture.Fixture.Create<string>());
        var entityId = await AddLocation(client, organisationId);

        var response = await UpdateLocation(client, organisationId, entityId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task For_Decentraalbeheerder_WithOwnOrganisation_Then_Returns_OK()
    {
        var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);

        var organisationId = _apiFixture.DecentraalbeheerderOrganisationId;
        var entityId = await AddLocation(client, organisationId);

        var response = await UpdateLocation(client, organisationId, entityId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task For_Decentraalbeheerder_WithOwnOrganisation_Then_List_Marks_Location_Editable()
    {
        var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);

        var organisationId = _apiFixture.DecentraalbeheerderOrganisationId;
        var entityId = _apiFixture.Fixture.Create<Guid>();
        using var addResponse = await ApiFixture.Post(
            client,
            $"/v1/organisations/{organisationId}/locations",
            new AddOrganisationLocationRequest
            {
                OrganisationLocationId = entityId,
                LocationId = await _apiFixture.Create.Location(),
                IsMainLocation = false,
            });
        addResponse.StatusCode.Should().Be(HttpStatusCode.Created, await addResponse.Content.ReadAsStringAsync());

        var response = await ApiFixture.Get(client, $"/v1/organisations/{organisationId}/locations");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var location = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement
            .EnumerateArray()
            .Single(x => x.GetProperty("organisationLocationId").GetGuid() == entityId);

        // ponytail: diagnostic for a CI-only failure; drop the reason once the cause is known.
        using var security = await ApiFixture.Get(client, "/v1/security");
        using var organisation = await ApiFixture.Get(client, $"/v1/organisations/{organisationId}");
        location.GetProperty("isEditable").GetBoolean().Should().BeTrue(
            "the decentraalbeheerder manages organisation {0}. Organisation: {1}. Security: {2}",
            organisationId,
            await organisation.Content.ReadAsStringAsync(),
            await security.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task For_Decentraalbeheerder_WithChildOrganisationInScope_Then_Returns_OK()
    {
        var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);

        var organisationId = _apiFixture.DecentraalbeheerderChildOrganisationId;
        var entityId = await AddLocation(client, organisationId);

        var response = await UpdateLocation(client, organisationId, entityId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task For_Decentraalbeheerder_WithOrganisationOutsideScope_Then_Returns_Forbidden()
    {
        var privilegedClient = await _apiFixture.CreateAlgemeenbeheerderClient();
        var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);

        var organisationId = _apiFixture.Fixture.Create<Guid>();
        await _apiFixture.Create.Organisation(organisationId, _apiFixture.Fixture.Create<string>());
        var entityId = await AddLocation(privilegedClient, organisationId);

        var response = await UpdateLocation(client, organisationId, entityId);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<Guid> AddLocation(HttpClient client, Guid organisationId)
    {
        var entityId = _apiFixture.Fixture.Create<Guid>();
        var locationId = await _apiFixture.Create.Location();

        await ApiFixture.Post(
            client,
            $"/v1/organisations/{organisationId}/locations",
            new AddOrganisationLocationRequest()
            {
                OrganisationLocationId = entityId,
                LocationId = locationId,
                IsMainLocation = false,
                LocationTypeId = null,
                ValidFrom = null,
                ValidTo = null,
            });

        return entityId;
    }


    private async Task<HttpResponseMessage> UpdateLocation(HttpClient client, Guid organisationId, Guid entityId)
    {
        var locationId = await _apiFixture.Create.Location();

        return await ApiFixture.Put(
            client,
            $"/v1/organisations/{organisationId}/locations/{entityId}",
            new UpdateOrganisationLocationRequest()
            {
                OrganisationLocationId = entityId,
                LocationId = locationId,
                IsMainLocation = false,
                LocationTypeId = null,
                ValidFrom = null,
                ValidTo = null,
            });
    }
}
