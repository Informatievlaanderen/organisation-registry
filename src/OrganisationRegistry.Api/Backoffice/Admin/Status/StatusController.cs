namespace OrganisationRegistry.Api.Backoffice.Admin.Status;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using ElasticSearch.Configuration;
using Infrastructure;
using Infrastructure.Helpers;
using Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using OrganisationRegistry.Configuration.Database.Configuration;
using OrganisationRegistry.Infrastructure;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Configuration;
using SqlServer.Configuration;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("status")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Administratie")]
public class StatusController : OrganisationRegistryController
{
    /// <summary>Vraag de status van de API op.</summary>
    /// <response code="200">Als de API actief en healthy is.</response>
    [HttpGet]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
        => await OkAsync("I'm ok!");

    /// <summary>Vraag de huidige feature toggle instellingen op.</summary>
    /// <response code="200">De huidige feature toggle instellingen.</response>
    [HttpGet]
    [Route("toggles")]
    [ProducesResponseType(typeof(TogglesConfigurationSection), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetToggles([FromServices] IOptions<TogglesConfigurationSection> toggles)
        => await OkAsync(toggles.Value);

    /// <summary>Vraag de huidige feature management statussen op.</summary>
    /// <response code="200">Een overzicht van features en hun status.</response>
    [HttpGet]
    [Route("features")]
    [ProducesResponseType(typeof(Dictionary<string, bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFeatures([FromServices] IFeatureManager featureManager)
    {
        var features = new Dictionary<string, bool>();
        await foreach (var featureName in featureManager.GetFeatureNamesAsync())
        {
            features.Add(featureName.ToCamelCase(), await featureManager.IsEnabledAsync(featureName));
        }

        return Ok(features);
    }

    /// <summary>Vraag de huidige configuratie-instellingen (enkel voor beheerders) op.</summary>
    /// <response code="200">De huidige configuratie-instellingen met verborgen gevoelige data.</response>
    [HttpGet]
    [Route("configuration")]
    [OrganisationRegistryAuthorize(RequiredPermissions = new[] { Permission.CanReadConfiguration })]
    public async Task<IActionResult> GetConfiguration(
        [FromServices] IConfiguration configuration,
        [FromServices] IExternalIpFetcher externalIpFetcher)
    {
        var apiConfiguration = configuration.GetSection(ApiConfigurationSection.Name).Get<ApiConfigurationSection>();

        var summary = new
        {
            Api = apiConfiguration,
            Configuration = configuration.GetSection(ConfigurationDatabaseConfiguration.Section).Get<ConfigurationDatabaseConfiguration>().Obfuscate(),
            ElasticSearch = configuration.GetSection(ElasticSearchConfiguration.Section).Get<ElasticSearchConfiguration>().Obfuscate(),
            Infrastructure = configuration.GetSection(InfrastructureConfigurationSection.Name).Get<InfrastructureConfigurationSection>().Obfuscate(),
            Logging = PrintConfig(configuration.GetSection("Logging")),
            Serilog = PrintConfig(configuration.GetSection("Serilog")),
            SqlServer = configuration.GetSection(SqlServerConfiguration.Section).Get<SqlServerConfiguration>().Obfuscate(),
            Toggles = configuration.GetSection(TogglesConfigurationSection.Name).Get<TogglesConfigurationSection>(),
            Ip = await externalIpFetcher.Fetch(),
        };

        var jsonSerializerSettings = GetJsonSerializerSettings();

        return new ContentResult
        {
            ContentType = "application/json",
            StatusCode = (int)HttpStatusCode.OK,
            Content = JsonConvert.SerializeObject(summary, Formatting.Indented, jsonSerializerSettings),
        };
    }

    private static JsonSerializerSettings GetJsonSerializerSettings()
    {
        var getSerializerSettings = JsonConvert.DefaultSettings ?? (() => new JsonSerializerSettings());
        var jsonSerializerSettings = getSerializerSettings();

        var maybeResolver = (DefaultContractResolver?)jsonSerializerSettings.ContractResolver;
        if (maybeResolver is not { } resolver)
            throw new NullReferenceException("Resolver should not be null");

        if (resolver.NamingStrategy is not { } namingStrategy)
            throw new NullReferenceException("Resolver.NamingStrategy should not be null");

        namingStrategy.ProcessDictionaryKeys = true;
        return jsonSerializerSettings;
    }

    private static Dictionary<string, object> PrintConfig(IConfiguration configuration)
    {
        return configuration.GetChildren().ToDictionary(x => x.Key, x => (object)x.Value ?? PrintConfig(x));
    }
}
