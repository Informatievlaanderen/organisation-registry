namespace OrganisationRegistry.Api.Infrastructure.Swagger;

using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// Adds a 406 and a 500 response to every operation, and gives the 401, 403, 404 and 500 responses an 'application/problem+json' example in the shape the API really
/// answers, unless the operation already has an example of its own.
/// The 401 and 403 responses added by the Basisregisters library have an English default description and no
/// content: they get a Dutch description, the problem schema and the example.
/// Register it after <see cref="ProblemJsonResponseFilter"/>.
/// </summary>
public class ProblemDetailsExampleFilter : IOperationFilter
{
    private const string ProblemJson = "application/problem+json";

    // What the API answers: ASP.NET Core's problem details for 401, 403 and 404 (checked on a deployed API
    // for 401 and 404; 403 follows the same mapping), BasicApiProblem for an unhandled exception (500).
    private static readonly Dictionary<string, (string Section, string Title)> Statuses = new()
    {
        ["401"] = ("15.5.2", "Unauthorized"),
        ["403"] = ("15.5.4", "Forbidden"),
        ["404"] = ("15.5.5", "Not Found"),
    };

    private const string InstanceExample = "/v1/foutmeldingen/d8faaf07c870562eba6cb18a49f4dbbe";

    private static JsonObject Example(string status)
        => Statuses.TryGetValue(status, out var known)
            ? new JsonObject
            {
                ["type"] = $"https://tools.ietf.org/html/rfc9110#section-{known.Section}",
                ["title"] = known.Title,
                ["detail"] = "",
                ["status"] = int.Parse(status),
                ["instance"] = InstanceExample,
            }
            : new JsonObject
            {
                ["title"] = "Er heeft zich een fout voorgedaan!",
                ["detail"] = "",
                ["httpStatus"] = status,
                ["reference"] = "d8faaf07c870562eba6cb18a49f4dbbe",
            };

    private static readonly Dictionary<string, string> Descriptions = new()
    {
        ["401"] = "Als er geen geldig Bearer-token is meegegeven.",
        ["403"] = "Als u niet beschikt over de correcte rechten om deze actie uit te voeren.",
    };

    // Added to every operation. A 406 (unsupported Accept) has an empty body.
    private static readonly Dictionary<string, string> AddedResponses = new()
    {
        ["406"] = "Als het gevraagde mediatype niet ondersteund wordt.",
        ["500"] = "Als er een interne fout is opgetreden.",
    };

    private static readonly string[] LibraryDefaults = { "Unauthorized request", "Forbidden request" };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses is null)
            return;

        foreach (var (status, description) in AddedResponses)
        {
            if (!operation.Responses.ContainsKey(status))
                operation.Responses[status] = new OpenApiResponse { Description = description };
        }

        foreach (var (status, response) in operation.Responses.Where(entry => entry.Key == "500" || Statuses.ContainsKey(entry.Key)))
        {
            if (response is not OpenApiResponse openApiResponse)
                continue;

            if (Descriptions.TryGetValue(status, out var libraryDescription)
                && openApiResponse.Description is { } current
                && LibraryDefaults.Any(current.StartsWith))
                openApiResponse.Description = libraryDescription;

            openApiResponse.Content ??= new Dictionary<string, OpenApiMediaType>();

            if (!openApiResponse.Content.TryGetValue(ProblemJson, out var mediaType))
            {
                if (openApiResponse.Content.Count > 0)
                    continue;

                mediaType = new OpenApiMediaType
                {
                    Schema = context.SchemaGenerator.GenerateSchema(status == "500" ? typeof(BasicApiProblem) : typeof(Microsoft.AspNetCore.Mvc.ProblemDetails), context.SchemaRepository),
                };
                openApiResponse.Content[ProblemJson] = mediaType;
            }

            mediaType.Example ??= Example(status);
        }
    }
}
