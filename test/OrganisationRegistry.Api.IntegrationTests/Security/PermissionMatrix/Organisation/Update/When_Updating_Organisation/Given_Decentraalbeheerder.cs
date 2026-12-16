namespace OrganisationRegistry.Api.IntegrationTests.Security.PermissionMatrix.Organisation.Update.When_Updating_Organisation;

using System;
using System.Linq;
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
/// voor <see cref="Role.DecentraalBeheerder" />, enkel op de eigen organisatie:
/// alle velden als die niet onder Vlimpersbeheer valt; anders enkel de niet-Vlimpers-velden
/// (beschrijving, beleidsvelden, tonen op Vlaamse overheid sites). Wijzigingen aan de
/// Vlimpers-velden worden dan (voorlopig) stil genegeerd.
///
/// Gebruikt de gedeelde dochterorganisatie van de decentraalbeheerder-persona (enige organisatie in
/// diens scope). De fixture vindt die terug op naam, en andere tests gebruiken ze ook: de naam en de
/// overige gegevens blijven daarom ongewijzigd, enkel korte naam en beschrijving veranderen.
/// </summary>
[Collection(ApiTestsCollection.Name)]
public class Given_Decentraalbeheerder
{
    private readonly ApiFixture _apiFixture;

    public Given_Decentraalbeheerder(ApiFixture apiFixture)
    {
        _apiFixture = apiFixture;
    }

    [Fact]
    public async Task For_OwnOrganisation_NotUnderVlimpersManagement_Then_Updates_All_Fields()
    {
        var organisationId = _apiFixture.DecentraalbeheerderChildOrganisationId;
        using var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);
        var request = ToRequest(await GetOrganisation(organisationId));
        request.ShortName = _apiFixture.Fixture.Create<string>();
        request.Description = _apiFixture.Fixture.Create<string>();

        using var response = await ApiFixture.Put(client, $"/v1/organisations/{organisationId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var organisation = await GetOrganisation(organisationId);
        organisation.GetProperty("shortName").GetString().Should().Be(request.ShortName);
        organisation.GetProperty("description").GetString().Should().Be(request.Description);
    }

    [Fact]
    public async Task For_OwnOrganisation_UnderVlimpersManagement_Then_Updates_Only_The_Non_Vlimpers_Fields()
    {
        var organisationId = _apiFixture.DecentraalbeheerderChildOrganisationId;
        var current = await GetOrganisation(organisationId);
        await SetVlimpersManagement(organisationId, true);
        try
        {
            using var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);
            var request = ToRequest(current);
            request.ShortName = _apiFixture.Fixture.Create<string>();
            request.Description = _apiFixture.Fixture.Create<string>();

            using var response = await ApiFixture.Put(client, $"/v1/organisations/{organisationId}", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var organisation = await GetOrganisation(organisationId);
            organisation.GetProperty("shortName").GetString().Should().Be(current.GetProperty("shortName").GetString());
            organisation.GetProperty("description").GetString().Should().Be(request.Description);
        }
        finally
        {
            await SetVlimpersManagement(organisationId, false);
        }
    }

    [Fact]
    public async Task For_OrganisationOutsideScope_Then_Returns_Forbidden()
    {
        var organisationId = _apiFixture.Fixture.Create<Guid>();
        await _apiFixture.Create.Organisation(organisationId, _apiFixture.Fixture.Create<string>());
        using var client = await _apiFixture.CreateDynamicClient(ApiFixture.Backoffice.Decentraalbeheerder);

        using var response = await ApiFixture.Put(
            client,
            $"/v1/organisations/{organisationId}",
            new UpdateOrganisationInfoRequest { Name = _apiFixture.Fixture.Create<string>() });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /// <summary>The organisation's current values, so an update only changes what the test sets.</summary>
    private static UpdateOrganisationInfoRequest ToRequest(JsonElement organisation)
        => new()
        {
            Name = organisation.GetProperty("name").GetString()!,
            ShortName = organisation.GetProperty("shortName").GetString(),
            Article = organisation.GetProperty("article").GetString(),
            Description = organisation.GetProperty("description").GetString(),
            PurposeIds = organisation.GetProperty("purposeIds").EnumerateArray().Select(x => Guid.Parse(x.GetString()!)).ToList(),
            ShowOnVlaamseOverheidSites = organisation.GetProperty("showOnVlaamseOverheidSites").GetBoolean(),
            ValidFrom = DateOrNull(organisation, "validFrom"),
            ValidTo = DateOrNull(organisation, "validTo"),
            OperationalValidFrom = DateOrNull(organisation, "operationalValidFrom"),
            OperationalValidTo = DateOrNull(organisation, "operationalValidTo"),
        };

    private static DateTime? DateOrNull(JsonElement organisation, string property)
        => organisation.GetProperty(property) is { ValueKind: JsonValueKind.String } value ? value.GetDateTime() : null;

    private async Task SetVlimpersManagement(Guid organisationId, bool underVlimpersManagement)
    {
        using var client = await _apiFixture.CreateAlgemeenbeheerderClient();
        using var response = await ApiFixture.Patch(
            client,
            $"/v1/organisations/{organisationId}/vlimpers",
            new VlimpersRequest { VlimpersManagement = underVlimpersManagement });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task<JsonElement> GetOrganisation(Guid organisationId)
    {
        using var client = await _apiFixture.CreateAlgemeenbeheerderClient();
        using var response = await ApiFixture.Get(client, $"/v1/organisations/{organisationId}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone();
    }
}
