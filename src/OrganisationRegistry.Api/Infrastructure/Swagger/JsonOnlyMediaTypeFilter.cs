namespace OrganisationRegistry.Api.Infrastructure.Swagger;

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// Keeps only 'application/json' on request bodies and success responses that offer it, and 'text/csv' only
/// on responses that really support it.
/// ASP.NET Core's JSON formatters also advertise the aliases 'text/json', 'application/*+json' and
/// 'application/json-patch+json', which repeat the same schema.
/// 'text/csv' is written by the CsvOutputFormatter, which only accepts lists, so it is kept on 'array' responses.
/// 'application/xml' is hidden on purpose: many list endpoints answer a 500 when it is requested.
/// Add it back to <see cref="KeepOnRequests"/> and <see cref="KeepOnResponses"/> once those are fixed.
/// 'text/plain' (see <see cref="TextPlainResponseFilter"/>) is kept, error responses are untouched.
/// This only changes the documentation, not the runtime behaviour.
/// </summary>
public class JsonOnlyMediaTypeFilter : IOperationFilter
{
    private const string Json = "application/json";
    private const string Csv = "text/csv";

    private static readonly string[] KeepOnRequests = { Json };
    private static readonly string[] KeepOnResponses = { Json, Csv, "text/plain" };

    // ReDoc selects the first media type, so 'application/json' goes first.
    private static readonly string[] Order = { Json, Csv, "text/plain" };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        Keep(operation.RequestBody?.Content, KeepOnRequests);

        if (operation.Responses is null)
            return;

        foreach (var (_, response) in operation.Responses.Where(entry => entry.Key.StartsWith("2")))
        {
            Keep(response.Content, KeepOnResponses);
            JsonFirst(response.Content);
            KeepCsvOnArrays(response.Content);
        }
    }

    private static int Rank(string mediaType)
    {
        var index = Array.IndexOf(Order, mediaType);

        return index < 0 ? int.MaxValue : index;
    }

    private static void JsonFirst(IDictionary<string, OpenApiMediaType>? content)
    {
        if (content is null || content.Count < 2)
            return;

        var ordered = content.OrderBy(entry => Rank(entry.Key)).ToList();
        content.Clear();
        foreach (var entry in ordered)
            content.Add(entry);
    }

    // CsvOutputFormatter only writes lists (IList), which is an 'array' in the OpenAPI schema.
    private static void KeepCsvOnArrays(IDictionary<string, OpenApiMediaType>? content)
    {
        if (content is null || !content.TryGetValue(Csv, out var mediaType))
            return;

        var isArray = mediaType.Schema?.Type is { } type && type.HasFlag(JsonSchemaType.Array);
        if (!isArray)
            content.Remove(Csv);
    }

    private static void Keep(IDictionary<string, OpenApiMediaType>? content, params string[] keep)
    {
        if (content is null || !content.ContainsKey(Json))
            return;

        foreach (var mediaType in content.Keys.Where(key => !keep.Contains(key)).ToList())
            content.Remove(mediaType);
    }
}
