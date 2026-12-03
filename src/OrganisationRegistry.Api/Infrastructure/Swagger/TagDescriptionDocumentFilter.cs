namespace OrganisationRegistry.Api.Infrastructure.Swagger;

using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// Maakt de documentatiepagina overzichtelijk: beschrijvingen en leesbare namen voor de tags,
/// en een indeling van de tags in groepen (ReDoc: <c>x-tagGroups</c> en <c>x-displayName</c>).
/// De tagnamen zelf blijven ongewijzigd, zodat bestaande links naar de documentatie blijven werken.
/// Tags die in geen enkele groep voorkomen (zoals de lege root-tag) worden niet getoond.
/// </summary>
public class TagDescriptionDocumentFilter : IDocumentFilter
{
    private sealed record TagInfo(string Name, string DisplayName, string Description);

    private sealed record TagGroup(string Name, string[] Tags);

    private static readonly TagInfo[] Tags =
    {
        // Authenticatie
        new(
            "Security",
            "Aanmelden",
            "Endpoints voor het aanmelden via ACM/IDM en het uitwisselen van een autorisatiecode voor een token."),
        new(
            "Authorization",
            "Huidige gebruiker",
            "De gegevens en rollen van de aangemelde gebruiker."),

        // Scherm APIs
        new(
            "Scherm APIs: Organisaties",
            "Organisaties",
            "Endpoints voor het beheren van organisaties en hun eigenschappen " +
            "zoals locaties, contacten, functies, hoedanigheden, sleutels, benamingen, " +
            "toepassingsgebieden, relaties, regelgeving en bankrekeningen."),
        new(
            "Scherm APIs: Organen",
            "Organen",
            "Endpoints voor het beheren van organen en hun eigenschappen " +
            "zoals zetels, mandaten, levensloopfasen, toepassingsgebieden, " +
            "organisaties en classificaties."),
        new(
            "Scherm APIs: Personen",
            "Personen",
            "Endpoints voor het beheren van personen en hun functies, " +
            "hoedanigheden en mandaten."),
        new(
            "Scherm APIs: Parameters",
            "Parameters",
            "Endpoints voor het opvragen en beheren van parameterlijsten " +
            "zoals types, categorieën en delegaties."),
        new(
            "Scherm APIs: Rapporten",
            "Rapporten",
            "Endpoints voor het opvragen van rapporten over organen, " +
            "organisaties, toepassingsgebieden en participatie."),
        new(
            "Scherm APIs: Administratie",
            "Administratie",
            "Endpoints voor administratief beheer: configuratie, events, " +
            "projecties en KBO-opzoekingen."),
        new(
            "ImportOrganisations",
            "Bulkimport",
            "Organisaties in bulk aanmaken of beëindigen via een bestand, en de resultaten van die imports opvolgen."),

        // Edit API
        new(
            "Organisaties",
            "Organisatie aanmaken",
            "Een organisatie aanmaken op basis van een KBO-nummer."),
        new(
            "OrganisationContacts",
            "Contactgegevens",
            "Contactgegevens van een organisatie toevoegen of aanpassen."),
        new(
            "Organisatiebankrekeningnummers",
            "Bankrekeningnummers",
            "Bankrekeningnummers van een organisatie toevoegen of aanpassen."),
        new(
            "Organisatieclassificaties",
            "Classificaties",
            "Organisatieclassificaties van een organisatie toevoegen of aanpassen."),
        new(
            "Organisatiesleutels",
            "Sleutels",
            "Organisatiesleutels van een organisatie toevoegen of aanpassen."),

        // Zoeken en export
        new(
            "Zoeken",
            "Zoeken",
            "Entiteiten opzoeken in de zoekindex."),
        new(
            "PowerBI",
            "Power BI-exports",
            "Organisaties, personen en organen exporteren als bestand, bedoeld voor Power BI."),
        new(
            "Dump",
            "Datadump",
            "Een volledige dump van de organisaties."),
    };

    private static readonly TagGroup[] Groups =
    {
        new("Authenticatie", new[] { "Security", "Authorization" }),
        new(
            "Scherm APIs",
            new[]
            {
                "Scherm APIs: Organisaties",
                "Scherm APIs: Organen",
                "Scherm APIs: Personen",
                "Scherm APIs: Parameters",
                "Scherm APIs: Rapporten",
                "Scherm APIs: Administratie",
                "ImportOrganisations",
            }),
        new(
            "Edit API",
            new[]
            {
                "Organisaties",
                "OrganisationContacts",
                "Organisatiebankrekeningnummers",
                "Organisatieclassificaties",
                "Organisatiesleutels",
            }),
        new("Zoeken en export", new[] { "Zoeken", "PowerBI", "Dump" }),
    };

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // De tags bestaan al (afgeleid van de operaties); een tag met dezelfde naam toevoegen doet niets.
        // Daarom passen we de bestaande tag aan, en voegen we er enkel een toe als ze nog niet bestaat.
        var tags = swaggerDoc.Tags ??= new HashSet<OpenApiTag>();

        foreach (var info in Tags)
        {
            var tag = tags.FirstOrDefault(t => t.Name == info.Name);
            if (tag is null)
            {
                tag = new OpenApiTag { Name = info.Name };
                tags.Add(tag);
            }

            tag.Description = info.Description;
            tag.Extensions ??= new Dictionary<string, IOpenApiExtension>();
            tag.Extensions["x-displayName"] = new JsonNodeExtension(JsonValue.Create(info.DisplayName));
        }

        var groups = new JsonArray(Groups
            .Select(group => new JsonObject
            {
                ["name"] = JsonValue.Create(group.Name),
                ["tags"] = new JsonArray(group.Tags.Select(tag => JsonValue.Create(tag)).ToArray()),
            })
            .ToArray());

        swaggerDoc.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        swaggerDoc.Extensions["x-tagGroups"] = new JsonNodeExtension(groups);
    }
}
