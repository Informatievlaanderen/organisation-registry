namespace OrganisationRegistry.Api.Infrastructure.Swagger;

using System.Text.RegularExpressions;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// The Basisregisters library appends " (Auth policies: ...)" to the summary of every protected operation.
/// The protection is already documented by the 401 and 403 responses, so the suffix is removed.
/// A document filter runs after all operation filters, so it also sees the library's suffix.
/// </summary>
public class AuthPoliciesSummaryDocumentFilter : IDocumentFilter
{
    private static readonly Regex Suffix = new(@"\s*\(Auth policies: [^)]*\)\s*$", RegexOptions.IgnoreCase);

    public static string? Strip(string? summary)
    {
        if (summary is null)
            return null;

        var stripped = Suffix.Replace(summary, string.Empty);

        return stripped.Length == 0 ? null : stripped;
    }

    public void Apply(OpenApiDocument document, DocumentFilterContext context)
    {
        if (document.Paths is null)
            return;

        foreach (var pathItem in document.Paths.Values)
        {
            if (pathItem.Operations is null)
                continue;

            foreach (var operation in pathItem.Operations.Values)
                operation.Summary = Strip(operation.Summary);
        }
    }
}
