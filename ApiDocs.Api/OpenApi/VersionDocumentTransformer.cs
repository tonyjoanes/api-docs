using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ApiDocs.Api.OpenApi;

/// <summary>
/// Enriches each per-version OpenAPI document with title, description, version
/// string, contact and licence information.
/// </summary>
/// <remarks>
/// This is the <em>new</em> .NET 9/10 approach: implement
/// <see cref="IOpenApiDocumentTransformer"/> and register it with
/// <c>AddOpenApi(documentName, options => options.AddDocumentTransformer&lt;T&gt;())</c>.
/// No Swashbuckle / NSwag required.
/// </remarks>
internal sealed class VersionDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        // The document name is the API version string we registered ("v1", "v2", …).
        var version = context.DocumentName;

        document.Info = new OpenApiInfo
        {
            Title       = $"Products API — {version.ToUpperInvariant()}",
            Version     = version,
            Description = version switch
            {
                "v1" => "Initial release. Basic CRUD for the product catalogue.",
                "v2" => "Adds category filtering, stock tracking and an `/categories` endpoint.",
                _    => string.Empty,
            },
            Contact = new OpenApiContact
            {
                Name  = "API Team",
                Email = "api@example.com",
            },
            License = new OpenApiLicense
            {
                Name = "MIT",
                Url  = new Uri("https://opensource.org/licenses/MIT"),
            },
        };

        return Task.CompletedTask;
    }
}
