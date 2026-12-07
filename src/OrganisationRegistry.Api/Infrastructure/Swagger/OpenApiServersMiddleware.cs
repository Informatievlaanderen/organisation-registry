namespace OrganisationRegistry.Api.Infrastructure.Swagger;

using System;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

/// <summary>
/// The OpenAPI document (served on /docs/v{version}/docs.json) lists a '/docs' server and a server built
/// from the request, with the scheme the app sees ('http' behind a TLS-terminating proxy). The API itself lives
/// on '/v{version}/...' of the public host, so '/docs' makes tools such as ReDoc call '/docs/v1/...'.
/// This replaces 'servers' with the one public base URL, using X-Forwarded-Proto and X-Forwarded-Host when set.
/// Register it before the swagger middleware.
/// </summary>
public class OpenApiServersMiddleware
{
    private static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private readonly RequestDelegate _next;

    public OpenApiServersMiddleware(RequestDelegate next) => _next = next;

    // /docs/{version}/docs.json
    private static bool IsDocsJson(PathString path)
    {
        var segments = (path.Value ?? string.Empty).Trim('/').Split('/');

        return segments.Length == 3
               && segments[0].Equals("docs", StringComparison.OrdinalIgnoreCase)
               && segments[2].Equals("docs.json", StringComparison.OrdinalIgnoreCase);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsDocsJson(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Compression further down the pipeline would hand us bytes we cannot parse.
        context.Request.Headers.Remove("Accept-Encoding");

        var original = context.Response.Body;
        await using var buffer = new MemoryStream();
        context.Response.Body = buffer;
        try
        {
            await _next(context);
        }
        finally
        {
            context.Response.Body = original;
        }

        buffer.Position = 0;
        var isJson = context.Response.StatusCode == StatusCodes.Status200OK
                     && context.Response.ContentType?.Contains("json") == true;

        if (isJson && JsonNode.Parse(buffer) is JsonObject document)
        {
            document["servers"] = new JsonArray(new JsonObject { ["url"] = BaseUrl(context.Request) });
            var bytes = JsonSerializer.SerializeToUtf8Bytes(document, Options);
            context.Response.ContentLength = bytes.Length;
            await original.WriteAsync(bytes);
            return;
        }

        buffer.Position = 0;
        await buffer.CopyToAsync(original);
    }

    private static string BaseUrl(HttpRequest request)
    {
        var scheme = First(request.Headers["X-Forwarded-Proto"].ToString()) ?? request.Scheme;
        var host = First(request.Headers["X-Forwarded-Host"].ToString()) ?? request.Host.Value;

        return $"{scheme}://{host}/";
    }

    private static string? First(string header)
        => header.Split(',').Select(value => value.Trim()).FirstOrDefault(value => value.Length > 0);
}
