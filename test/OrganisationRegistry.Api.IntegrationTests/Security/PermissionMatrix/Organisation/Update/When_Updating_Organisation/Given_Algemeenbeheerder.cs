namespace OrganisationRegistry.Api.IntegrationTests.Security.PermissionMatrix.Organisation.Update.When_Updating_Organisation;

using System;
using System.Collections.Generic;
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
/// voor <see cref="Role.AlgemeenBeheerder" />: alle velden, op elke organisatie, ook onder Vlimpersbeheer.
/// </summary>
[Collection(ApiTestsCollection.Name)]
public class Given_Algemeenbeheerder
{
    private readonly ApiFixture _apiFixture;

    public Given_Algemeenbeheerder(ApiFixture apiFixture)
    {
        _apiFixture = apiFixture;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Then_Updates_All_Fields(bool underVlimpersManagement)
    {
        using var client = await _apiFixture.CreateAlgemeenbeheerderClient();
        var organisationId = await CreateOrganisation(client, underVlimpersManagement);
        var newName = _apiFixture.Fixture.Create<string>();
        var newDescription = _apiFixture.Fixture.Create<string>();

        using var response = await ApiFixture.Put(
            client,
            $"/v1/organisations/{organisationId}",
            new UpdateOrganisationInfoRequest
            {
                Name = newName,
                Description = newDescription,
                PurposeIds = new List<Guid>(),
                ShowOnVlaamseOverheidSites = false,
            });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var getResponse = await ApiFixture.Get(client, $"/v1/organisations/{organisationId}");
        var organisation = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync()).RootElement;
        organisation.GetProperty("name").GetString().Should().Be(newName);
        organisation.GetProperty("description").GetString().Should().Be(newDescription);
    }

    private async Task<Guid> CreateOrganisation(HttpClient client, bool underVlimpersManagement)
    {
        var organisationId = _apiFixture.Fixture.Create<Guid>();
        await _apiFixture.Create.Organisation(organisationId, _apiFixture.Fixture.Create<string>());

        if (underVlimpersManagement)
        {
            using var response = await ApiFixture.Patch(
                client,
                $"/v1/organisations/{organisationId}/vlimpers",
                new VlimpersRequest { VlimpersManagement = true });
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        return organisationId;
    }
}
