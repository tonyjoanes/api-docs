using Asp.Versioning;
using Scalar.AspNetCore;
using ApiDocs.Api.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────────────────────────
// API Versioning
// ──────────────────────────────────────────────────────────────────────────────
builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion                = new ApiVersion(1);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions                = true; // adds api-supported-versions header
        options.ApiVersionReader                 = new UrlSegmentApiVersionReader();
    })
    .AddApiExplorer(options =>
    {
        // Format the version as "'v'major[.minor]" (e.g. "v1", "v2").
        options.GroupNameFormat           = "'v'V";
        options.SubstituteApiVersionInUrl = true;
    });

// ──────────────────────────────────────────────────────────────────────────────
// OpenAPI document generation — NEW .NET 8 approach (no Swashbuckle / NSwag)
//
// Microsoft.AspNetCore.OpenApi generates an OpenAPI 3.1 document from the
// controller metadata at build time.  Each API version gets its own dedicated
// document so consumers can target a specific contract.
// ──────────────────────────────────────────────────────────────────────────────
builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer<VersionDocumentTransformer>();
});

builder.Services.AddOpenApi("v2", options =>
{
    options.AddDocumentTransformer<VersionDocumentTransformer>();
});

builder.Services.AddControllers();

var app = builder.Build();

// ──────────────────────────────────────────────────────────────────────────────
// OpenAPI endpoints
// Serves raw JSON specs at:
//   GET /openapi/v1.json
//   GET /openapi/v2.json
// ──────────────────────────────────────────────────────────────────────────────
app.MapOpenApi();

// ──────────────────────────────────────────────────────────────────────────────
// Scalar — modern interactive API reference UI (replaces Swagger UI)
//
// Renders both version documents.  Navigate to:
//   /scalar/v1
//   /scalar/v2
// ──────────────────────────────────────────────────────────────────────────────
app.MapScalarApiReference(options =>
{
    options
        .WithTitle("Products API Reference")
        .WithTheme(ScalarTheme.DeepSpace)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
