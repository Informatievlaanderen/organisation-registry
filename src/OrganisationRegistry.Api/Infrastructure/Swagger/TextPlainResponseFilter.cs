namespace OrganisationRegistry.Api.Infrastructure.Swagger;

using System.Linq;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// Removes 'text/plain' from the success responses that do not return a string.
/// ASP.NET Core's StringOutputFormatter is always registered and ApiExplorer advertises
/// 'text/plain' for every typed response, although the formatter only writes strings.
/// This only changes the documentation, not the runtime behaviour.
/// </summary>
public class TextPlainResponseFilter : IOperationFilter
{
    private const string TextPlain = "text/plain";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses is null)
            return;

        foreach (var (_, response) in operation.Responses.Where(entry => entry.Key.StartsWith("2")))
        {
            if (response.Content is null || !response.Content.TryGetValue(TextPlain, out var mediaType))
                continue;

            var returnsString = mediaType.Schema?.Type is { } type && type.HasFlag(JsonSchemaType.String);
            if (!returnsString)
                response.Content.Remove(TextPlain);
        }
    }
}
