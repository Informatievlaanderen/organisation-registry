namespace OrganisationRegistry.Api.Infrastructure;

using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Api.Security;
using Autofac;
using Be.Vlaanderen.Basisregisters.Api;
using Be.Vlaanderen.Basisregisters.Api.Search.Filtering;
using Be.Vlaanderen.Basisregisters.Api.Search.Pagination;
using Be.Vlaanderen.Basisregisters.Api.Search.Sorting;
using Configuration;
using global::OpenTelemetry.Trace;
using HostedServices;
using IdempotentAPI.Cache.DistributedCache.Extensions.DependencyInjection;
using IdempotentAPI.Extensions.DependencyInjection;
using IdentityModel.AspNetCore.OAuth2Introspection;
using Magda;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Asp.Versioning.ApiExplorer;
using ElasticSearch.Configuration;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.FeatureManagement;
using OrganisationRegistry.Configuration.Database;
using OrganisationRegistry.Configuration.Database.Configuration;
using Microsoft.Net.Http.Headers;
using OrganisationRegistry.Api.Infrastructure.Validation;
using Microsoft.OpenApi;
using Newtonsoft.Json;
using OpenTelemetry.Extensions;
using OrganisationRegistry.Infrastructure;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Cache;
using OrganisationRegistry.Infrastructure.Configuration;
using OrganisationRegistry.Infrastructure.Infrastructure.Json;
using OrganisationRegistry.Magda;
using Search;
using Security;
using Serilog;
using SqlServer.Configuration;
using SqlServer.Infrastructure;
using Swagger;

public class Startup
{
    private const string DatabaseTag = "db";

    private readonly IConfiguration _configuration;
    private readonly ILoggerFactory _loggerFactory;

    private IServiceCollection? _services;
    private readonly ILogger<Startup> _logger;

    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
        // .NET 10 no longer resolves ILoggerFactory during Startup activation.
        // Bootstrap a Serilog-backed factory manually; Serilog is configured by UseDefaultForApi.
        _loggerFactory = new Serilog.Extensions.Logging.SerilogLoggerFactory(Serilog.Log.Logger, dispose: false);
        _logger = _loggerFactory.CreateLogger<Startup>();
    }

    /// <summary>Configures services for the application.</summary>
    /// <param name="services">The collection of services to configure the application with.</param>
    public void ConfigureServices(IServiceCollection services)
    {
        _services = services;

        // .NET 10: IOptions<T> bindings must be registered here (during ConfigureServices) so they
        // are picked up by AutofacServiceProviderFactory.Populate. Registering them later inside
        // Autofac module ctors is too late — Populate has already run.
        services
            .Configure<ApiConfigurationSection>(_configuration.GetSection(ApiConfigurationSection.Name))
            .Configure<EditApiConfigurationSection>(_configuration.GetSection(EditApiConfigurationSection.Name))
            .Configure<OpenIdConnectConfigurationSection>(_configuration.GetSection(OpenIdConnectConfigurationSection.Name))
            .Configure<AuthorizationConfigurationSection>(_configuration.GetSection(AuthorizationConfigurationSection.Name))
            .Configure<InfrastructureConfigurationSection>(_configuration.GetSection(InfrastructureConfigurationSection.Name))
            .Configure<TogglesConfigurationSection>(_configuration.GetSection(TogglesConfigurationSection.Name))
            .Configure<SqlServer.Configuration.SqlServerConfiguration>(_configuration.GetSection(SqlServer.Configuration.SqlServerConfiguration.Section))
            .Configure<OrganisationRegistry.ElasticSearch.Configuration.ElasticSearchConfiguration>(_configuration.GetSection(OrganisationRegistry.ElasticSearch.Configuration.ElasticSearchConfiguration.Section))
            .Configure<ConfigurationDatabaseConfiguration>(_configuration.GetSection(ConfigurationDatabaseConfiguration.Section));

        var configurationDatabaseConfiguration = _configuration.GetSection(ConfigurationDatabaseConfiguration.Section).Get<ConfigurationDatabaseConfiguration>();
        if (!string.IsNullOrWhiteSpace(configurationDatabaseConfiguration?.ConnectionString))
        {
            services.AddDbContext<ConfigurationContext>(options => options
                .UseSqlServer(configurationDatabaseConfiguration.ConnectionString, sqlServerOptions =>
                {
                    sqlServerOptions
                        .EnableRetryOnFailure()
                        .MigrationsHistoryTable(MigrationTables.Default, WellknownSchemas.BackofficeSchema);
                }));
        }
        else
        {
            services.AddDbContext<ConfigurationContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        }

        // Idempotency support for client-supplied-id Create endpoints: a client resending the
        // same request (identified by the Idempotency-Key header) within the cache window gets
        // back the original cached response instead of re-executing the command. Backed by an
        // in-memory IDistributedCache since the API currently runs as a single instance; replace
        // with a SQL Server- or Redis-backed IDistributedCache registration here if the API is
        // ever scaled out to multiple replicas.
        // NOTE: IdempotentAttribute.CreateInstance() always resolves IIdempotencyOptions
        // from DI (even though it is only used when UseIdempotencyOption = true on the
        // attribute), so it must always be registered or filter creation throws.
        services.AddDistributedMemoryCache();
        services.AddIdempotentAPI(new IdempotentAPI.Core.IdempotencyOptions());
        services.AddIdempotentAPIUsingDistributedCache();

        JsonConvert.DefaultSettings =
            () => JsonSerializerSettingsProvider.CreateSerializerSettings().ConfigureForOrganisationRegistry();

        Migrations.Run(_configuration.GetSection(SqlServerConfiguration.Section).Get<SqlServerConfiguration>());
        InitialiseOrafinKeyTypeConfiguration.Run(_configuration, _loggerFactory.CreateLogger<Startup>());
        var openIdConfiguration = _configuration.GetSection(OpenIdConnectConfigurationSection.Name)
            .Get<OpenIdConnectConfigurationSection>();
        var apiConfiguration =
            _configuration.GetSection(ApiConfigurationSection.Name).Get<ApiConfigurationSection>();
        var editApiConfiguration = _configuration.GetSection(EditApiConfigurationSection.Name)
            .Get<EditApiConfigurationSection>();
        var tokenExchangeConfiguration = _configuration.GetSection("TokenExchange").Get<TokenExchangeConfiguration>();
        var tokenExchangeEnabled = TokenExchangeSchemeSelector.IsEnabled(tokenExchangeConfiguration);
        var skipTokensWithDots = _configuration.GetValue("Authentication:SkipTokensWithDots", true);

        if (apiConfiguration.KboCertificate is { } kboCertificate && kboCertificate.IsNotEmptyOrWhiteSpace())
        {
            MagdaClientCertificate? clientCertificate = null;
            try
            {
                clientCertificate = MagdaClientCertificate.Create(
                    kboCertificate,
                    apiConfiguration.RijksRegisterCertificatePwd);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex,
                    "##########################################################################################\n" +
                    "# MAGDA CERTIFICATE INVALID: KboCertificate is set but could not be loaded.             #\n" +
                    "# The application will start but all Magda calls will fail.                             #\n" +
                    "# Verify that ApiConfiguration:KboCertificate contains a valid base-64 encoded PFX.    #\n" +
                    "##########################################################################################");
            }

            if (clientCertificate is not null)
            {
                services
                    .AddHttpClient()
                    .AddHttpClient(MagdaModule.HttpClientName)
                    .ConfigurePrimaryHttpMessageHandler(() => new MagdaHttpClientHandler(clientCertificate));
            }
            else
            {
                services
                    .AddHttpClient()
                    .AddHttpClient(MagdaModule.HttpClientName)
                    .ConfigurePrimaryHttpMessageHandler(() => new InvalidCertificateMagdaHttpClientHandler());
            }
        }
        else
        {
            services
                .AddHttpClient()
                .AddHttpClient(MagdaModule.HttpClientName);

            _logger.LogWarning("Magda clientcertificate not configured");
        }
        const string BearerOrIntrospection = "BearerOrIntrospection";

        services
            .AddHostedService<ScheduledCommandsService>()
            .AddHostedService<SyncFromKboService>()
            .AddHostedService<SyncRemovedItemsService>()
            .AddHostedService<ProcessImportedFilesService>()
            .AddHostedService<MEPCalculatorService>()
            .AddHostedService<InitialiseEmptyProjectionsService>()
                .AddAuthentication(
                    options =>
                    {
                        options.DefaultScheme = BearerOrIntrospection;
                        options.DefaultAuthenticateScheme = BearerOrIntrospection;
                        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    })

            .AddPolicyScheme(BearerOrIntrospection, "JWT or opaque token", options =>
            {
                options.ForwardDefaultSelector = context =>
                    TokenExchangeSchemeSelector.SelectDefaultScheme(context, tokenExchangeEnabled);
            })
            .AddJwtBearer(
                JwtBearerDefaults.AuthenticationScheme,
                options =>
                {
                    options.TokenValidationParameters =
                        new OrganisationRegistryTokenValidationParameters(openIdConfiguration);
                })
            .AddOAuth2Introspection(
                AuthenticationSchemes.EditApi,
                options =>
                {
                    options.ClientId = editApiConfiguration.ClientId;
                    options.ClientSecret = editApiConfiguration.ClientSecret;
                    options.Authority = editApiConfiguration.Authority;
                    options.IntrospectionEndpoint = editApiConfiguration.IntrospectionEndpoint;

                    options.Events = IntrospectionLogging.Create(AuthenticationSchemes.EditApi, "Edit Api Authentication failed", "Edit Api Authentication validated");
                    IntrospectionCaching.Apply(options, "or:editapi:", TimeSpan.FromMinutes(2), skipTokensWithDots);
                })
            .AddOAuth2Introspection(
                AuthenticationSchemes.TokenExchange,
                options =>
                {
                    if (tokenExchangeEnabled)
                    {
                        options.Authority = Required(tokenExchangeConfiguration.Authority, nameof(tokenExchangeConfiguration.Authority));
                        options.ClientId = Required(tokenExchangeConfiguration.ClientId, nameof(tokenExchangeConfiguration.ClientId));
                        options.ClientSecret = Required(tokenExchangeConfiguration.ClientSecret, nameof(tokenExchangeConfiguration.ClientSecret));
                        options.IntrospectionEndpoint = Required(
                            tokenExchangeConfiguration.IntrospectionEndpoint,
                            nameof(tokenExchangeConfiguration.IntrospectionEndpoint));

                        options.Events = IntrospectionLogging.Create(AuthenticationSchemes.TokenExchange, "Token Exchange failed", "Token Exchange validated");
                        IntrospectionCaching.Apply(options, "or:tokenexchange:", tokenExchangeConfiguration.CacheTtl, skipTokensWithDots);
                    }
                })
            .Services
            .Configure<TokenExchangeConfiguration>(_configuration.GetSection(TokenExchangeConfiguration.Section))
            .AddTransient<IClaimsTransformation, TokenExchangeClaimsTransformation>()
            .AddSingleton<IActionContextAccessor, ActionContextAccessor>()
            .AddSingleton<ISecurityService, SecurityService>()
            .AddSingleton<ICache<OrganisationSecurityInformation>, OrganisationSecurityCache>()
            .AddSingleton<IOrganisationRegistryConfiguration>(
                new OrganisationRegistryConfiguration(
                    _configuration
                        .GetSection(ApiConfigurationSection.Name)
                        .Get<ApiConfigurationSection>(),
                    _configuration
                        .GetSection(OrganisationTerminationConfigurationSection.Name)
                        .Get<OrganisationTerminationConfigurationSection>(),
                    _configuration
                        .GetSection(AuthorizationConfigurationSection.Name)
                        .Get<AuthorizationConfigurationSection>(),
                    _configuration
                        .GetSection(CachingConfigurationSection.Name)
                        .Get<CachingConfigurationSection>(),
                    _configuration
                        .GetSection(HostedServicesConfigurationSection.Name)
                        .Get<HostedServicesConfigurationSection>()))
            .AddScoped<IElasticSearchFacade, ElasticSearchFacade>()
            .AddFeatureManagement()
            .Services
            .ConfigureDefaultForApi<Startup>(
                new StartupConfigureOptions
                {
                    Cors =
                    {
                        Origins = _configuration
                            .GetSection("Cors")
                            .GetChildren()
                            .Select(c => c.Value)
                            .ToArray(),
                        ExposedHeaders = new[] { SearchConstants.SearchMetaDataHeaderName },
                        Headers =
                            new []
                            {
                                HeaderNames.Accept,
                                HeaderNames.ContentType,
                                HeaderNames.Origin,
                                HeaderNames.Authorization,
                                HeaderNames.IfMatch,
                                ExtractFilteringRequestExtension.HeaderName,
                                AddSortingExtension.HeaderName,
                                AddPaginationExtension.HeaderName,
                                "traceparent",
                                "tracestate"
                            },
                    },
                    Localization =
                    {
                        DefaultCulture = new CultureInfo("nl-BE")
                            { DateTimeFormat = { FirstDayOfWeek = DayOfWeek.Monday } },
                    },
                    Swagger =
                    {
                        MiddlewareHooks =
                        {
                            AfterSwaggerGen = x =>
                            {
                                x.EnableAnnotations();
                                x.OperationFilter<ProblemJsonResponseFilter>();
                                x.OperationFilter<ProblemDetailsExampleFilter>();
                                x.OperationFilter<PaginationHeaderOperationFilter>();
                                x.OperationFilter<TextPlainResponseFilter>();
                                x.OperationFilter<JsonOnlyMediaTypeFilter>();
                                x.CustomSchemaIds(type => type.ToString());
                                x.DocumentFilter<TagDescriptionDocumentFilter>();
                                x.DocumentFilter<AuthPoliciesSummaryDocumentFilter>();
                            },
                        },
                        ApiInfo = (_, description) => new OpenApiInfo
                        {
                            Version = description.ApiVersion.ToString(),
                            Title = "Basisregisters Vlaanderen Organisation Registry API",
                            Description = GetApiLeadingText(description),
                            Contact = new OpenApiContact
                            {
                                Name = "Digitaal Vlaanderen",
                                Email = "digitaal.vlaanderen@vlaanderen.be",
                                Url = new Uri("https://legacy.basisregisters.vlaanderen"),
                            },
                        },
                        XmlCommentPaths = new[]
                        {
                            typeof(Startup).GetTypeInfo().Assembly.GetName().Name,
                        }!,
                    },
                    Server =
                    {
                        VersionHeaderName = "x-wegwijs-version",
                    },
                    MiddlewareHooks =
                    {
                        Authorization = options =>
                        {
                            options.AddPolicy(
                                PolicyNames.Organisations,
                                builder => builder.RequireClaim(
                                    AcmIdmConstants.Claims.Scope,
                                    AcmIdmConstants.Scopes.TestClient));

                            options.AddPolicy(
                                PolicyNames.BankAccounts,
                                builder => builder.RequireClaim(
                                    AcmIdmConstants.Claims.Scope,
                                    AcmIdmConstants.Scopes.TestClient));

                            options.AddPolicy(
                                PolicyNames.OrganisationClassifications,
                                builder => builder.RequireClaim(
                                    AcmIdmConstants.Claims.Scope,
                                    AcmIdmConstants.Scopes.TestClient));

                            options.AddPolicy(
                                PolicyNames.OrganisationContacts,
                                builder => builder.RequireClaim(
                                    AcmIdmConstants.Claims.Scope,
                                    AcmIdmConstants.Scopes.TestClient));

                            options.AddPolicy(
                                PolicyNames.Keys,
                                builder => builder.RequireClaim(
                                    AcmIdmConstants.Claims.Scope,
                                    AcmIdmConstants.Scopes.OrafinBeheerder,
                                    AcmIdmConstants.Scopes.TestClient)
                            );

                            options.AddPolicy(
                                PolicyNames.BackofficeUser,
                                builder => builder
                                    .AddAuthenticationSchemes(TokenExchangeSchemeSelector.WithTokenExchangeIfEnabled(
                                        new[] { JwtBearerDefaults.AuthenticationScheme }, tokenExchangeEnabled))
                                    .RequireAuthenticatedUser()
                                    .RequireClaim(AcmIdmConstants.Claims.AcmId));

                        },
                        ConfigureJsonOptions = options => { options.SerializerSettings.ConfigureForOrganisationRegistry(); },
                        ConfigureMvcCore = cfg =>
                        {
                            cfg.OutputFormatters.Add(new CsvOutputFormatter(new CsvFormatterOptions()));
                            cfg.FormatterMappings.SetMediaTypeMappingForFormat(
                                "csv",
                                MediaTypeHeaderValue.Parse("text/csv"));
                            cfg.EnableEndpointRouting = false;
                            cfg.Conventions.Add(new IdempotencyConvention());
                        },
                        AfterMvc = builder => builder
                            .AddFormatterMappings()
                            .ConfigureApiBehaviorOptions(
                                options => { options.SuppressModelStateInvalidFilter = true; }),
                        AfterHealthChecks = health =>
                        {
                            var connectionStrings = _configuration
                                .GetSection("ConnectionStrings")
                                .GetChildren();

                            foreach (var connectionString in connectionStrings)
                                health.AddSqlServer(
                                    connectionString.Value,
                                    name: $"sqlserver-{connectionString.Key.ToLowerInvariant()}",
                                    tags: new[] { DatabaseTag, "sql", "sqlserver" });

                            health.AddDbContextCheck<OrganisationRegistryContext>(
                                $"dbcontext-{nameof(OrganisationRegistryContext).ToLowerInvariant()}",
                                tags: new[] { DatabaseTag, "sql", "sqlserver" });
                        },
                    },
                });

        // After ConfigureDefaultForApi: it registers MVC, whose model validator this wraps.
        services.AddFluentValidationToModelValidation(typeof(Startup).Assembly);

        services.AddOpenTelemetry(
            builder => builder
                .AddHttpClientInstrumentation()
                .AddAspNetCoreWithDistributedTracing());
    }

    public void ConfigureContainer(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterModule(new MagdaModule(_configuration));
        containerBuilder.RegisterModule(new ApiModule(_configuration, _services!, _loggerFactory));
    }

    public void Configure(
        IServiceProvider serviceProvider,
        IApplicationBuilder app,
        IWebHostEnvironment env,
        IHostApplicationLifetime appLifetime,
        ILoggerFactory loggerFactory,
        IApiVersionDescriptionProvider apiVersionProvider,
        HealthCheckService healthCheckService,
        ILifetimeScope applicationContainer)
    {
        StartupHelpers.CheckDatabases(healthCheckService, DatabaseTag, loggerFactory).GetAwaiter().GetResult();

        app
            .UseMiddleware<OpenApiServersMiddleware>()
            .UseDefaultForApi(
                new StartupUseOptions
                {
                    Common =
                    {
                        ApplicationContainer = applicationContainer,
                        ServiceProvider = serviceProvider,
                        HostingEnvironment = env,
                        ApplicationLifetime = appLifetime,
                        LoggerFactory = loggerFactory,
                    },
                    Api =
                    {
                        VersionProvider = apiVersionProvider,
                        Info = groupName => $"Basisregisters Vlaanderen - Organisation Registry API {groupName}",
                        CSharpClientOptions =
                        {
                            ClassName = "OrganisationRegistry",
                            Namespace = "Be.Vlaanderen.Basisregisters",
                        },
                        TypeScriptClientOptions =
                        {
                            ClassName = "OrganisationRegistry",
                        },
                    },
                    MiddlewareHooks =
                    {
                        EnableAuthorization = true,

                        AfterMiddleware = x => x
                            .UseMiddleware<ApplicationStatusMiddleware>()
                            .UseMiddleware<AddNoCacheHeadersMiddleware>()
                            .UseMiddleware<ConfigureClaimsPrincipalSelectorMiddleware>(),

                        AfterHealthChecks = x => x
                            .InitialiseAndUpdateDatabase()
                            .UseOrganisationRegistryExceptionHandler(loggerFactory)
                            .UseOrganisationRegistryEventSourcing()
                            //.UseOrganisationRegistryCookieAuthentication(tokenValidationParameters)
                            //.UseOrganisationRegistryJwtBearerAuthentication(tokenValidationParameters)
                            .UseAuthentication(),
                    },
                });

        appLifetime.ApplicationStarted.Register(() =>
            app.ApplicationServices.GetRequiredService<IOptions<ElasticSearchConfiguration>>().Value.FormatStartupInfo(app.ApplicationServices.GetRequiredService<ILogger<Startup>>()));
    }

    private const string SchermApiIntro =
        "\n\n" +
        "## Overzicht\n\n" +
        "De documentatie is opgedeeld in vier delen:\n\n" +
        "| Deel | Waarvoor | Toegang |\n" +
        "|---|---|---|\n" +
        "| **Authenticatie** | Gegevens van de huidige gebruiker | Zie de endpoints |\n" +
        "| **Scherm APIs** | Beheers-API's van de beheerinterface: organisaties, organen, personen, parameters, rapporten, administratie en bulkimport | ACM/IDM Bearer-token voor de beschermde endpoints, de andere zijn anoniem |\n" +
        "| **Edit API** | Organisaties, contactgegevens, bankrekeningnummers, classificaties en sleutels aanmaken of aanpassen vanuit andere systemen | Beschermd: Bearer-token met de vereiste scope |\n" +
        "| **Zoeken en export** | Zoeken, Power BI-exports en datadump | Anoniem |\n\n" +
        "---\n\n" +
        "## Scherm APIs \u2014 algemene werking\n\n" +
        "De **Scherm APIs** zijn de interne beheers-API's van het Organisatieregister van Digitaal Vlaanderen. " +
        "Ze zijn uitsluitend bedoeld voor gebruik door de beheerinterface en vereisen authenticatie via **ACM/IDM**.\n\n" +
        "---\n\n" +
        "### Authenticatie\n\n" +
        "Beschermde Scherm API-endpoints vereisen een geldig **Bearer-token** van ACM/IDM. " +
        "Voeg het token toe als HTTP-header:\n\n" +
        "```\nAuthorization: Bearer <token>\n```\n\n" +
        "Endpoints die `401` en `403` documenteren zijn beschermd. Alle andere endpoints, zoals de organisatie- en orgaandetails " +
        "en de parameterlijsten, zijn anoniem bereikbaar. Voor een niet-aangemelde gebruiker zijn alle `permissions`-velden in de response `false`.\n\n" +
        "---\n\n" +
        "### Paginering\n\n" +
        "Lijstendpoints ondersteunen paginering via de `x-pagination` request-header.\n\n" +
        "**Request-header:**\n\n" +
        "| Waarde | Betekenis |\n" +
        "|---|---|\n" +
        "| `1,10` | Pagina 1, 10 items per pagina |\n" +
        "| `2,25` | Pagina 2, 25 items per pagina |\n" +
        "| `none` | Geen paginering \u2014 geeft alle resultaten terug |\n\n" +
        "**Response-header:**\n\n" +
        "De server geeft `x-pagination` terug als JSON-object:\n\n" +
        "```json\n{ \"currentPage\": 1, \"itemsPerPage\": 10, \"totalItems\": 42, \"totalPages\": 5 }\n```\n\n" +
        "---\n\n" +
        "### Sortering\n\n" +
        "Lijstendpoints ondersteunen sortering via de `x-sorting` request-header.\n\n" +
        "**Formaat:** `<richting>,<veldnaam>`\n\n" +
        "| Voorbeeld | Betekenis |\n" +
        "|---|---|\n" +
        "| `Ascending,name` | Oplopend sorteren op veld `name` |\n" +
        "| `Descending,name` | Aflopend sorteren op veld `name` |\n\n" +
        "De beschikbare veldnamen zijn afhankelijk van het endpoint.\n\n" +
        "---\n\n" +
        "### Foutformaat\n\n" +
        "Fouten worden teruggegeven als **RFC 7807 Problem Details**:\n\n" +
        "| Statuscode | Betekenis |\n" +
        "|---|---|\n" +
        "| `200 OK` | Verzoek geslaagd |\n" +
        "| `400 Bad Request` | Ongeldige invoer of validatiefout |\n" +
        "| `401 Unauthorized` | Er is geen geldig Bearer-token meegegeven |\n" +
        "| `403 Forbidden` | Geldig token, maar de gebruiker heeft niet de vereiste permissie voor dit endpoint |\n" +
        "| `404 Not Found` | Resource bestaat niet |\n" +
        "| `500 Internal Server Error` | Onverwachte fout aan serverzijde |\n";

    private static string GetApiLeadingText(ApiVersionDescription description)
        => $"Momenteel leest u de documentatie voor versie {description.ApiVersion} van de Basisregisters Vlaanderen Organisation Registry API{(description.IsDeprecated ? ", **deze API versie is niet meer ondersteund**." : ".")}"
           + SchermApiIntro;

    /// <summary>
    /// Guards a configuration value that the application cannot do anything sensible without,
    /// naming the environment variable that sets it.
    /// </summary>
    private static string Required(string? value, string key)
        => !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException(
                $"{TokenExchangeConfiguration.Section}:{key} is not configured. " +
                $"Set the {TokenExchangeConfiguration.Section}__{key} environment variable.");
}
