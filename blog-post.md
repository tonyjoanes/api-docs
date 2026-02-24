# Say Goodbye to Swashbuckle: Modern API Documentation in .NET 10

For years, if you wanted API documentation in ASP.NET Core, the answer was always the same: add Swashbuckle, configure SwaggerGen, drop in Swagger UI and call it done. It worked. Most of us stopped thinking about it.

That era is over.

.NET 9 shipped a first-party OpenAPI integration built directly into the framework. No third-party packages for spec generation, no Swagger UI, and no more fighting with Swashbuckle's reflection-heavy configuration model. In this post I'll walk through exactly how to set it up with real, versioned controllers — the same setup I use when demoing this to teams moving off the old stack.

---

## What's changed and why it matters

The old stack looked like this:

```
Swashbuckle.AspNetCore   → generates the OpenAPI spec
Swagger UI               → renders the interactive docs
ISchemaFilter / IOperationFilter → customise the spec (painful)
```

The new stack:

```
Microsoft.AspNetCore.OpenApi  → generates the OpenAPI 3.1 spec (built-in)
Scalar.AspNetCore             → renders the interactive docs (beautiful)
IOpenApiDocumentTransformer   → customise the spec (clean interface)
```

Three things stand out immediately:

1. **OpenAPI 3.1** — Swashbuckle targets 3.0. The built-in generator targets 3.1, which has better JSON Schema alignment and nullable handling.
2. **No reflection gymnastics** — customisation goes through a proper interface rather than filter chains wired together with magic strings.
3. **Scalar** — this isn't a cosmetic swap. Scalar has first-class support for multiple authentication schemes, request history, environment variables, and generated code snippets for a dozen languages. Swagger UI hasn't seen meaningful UI investment in years.

---

## The project setup

I'll use a Products API with two versions. V1 is basic CRUD. V2 adds category filtering and stock tracking — a realistic evolution that shows why versioning matters.

The NuGet packages you need:

```xml
<PackageReference Include="Asp.Versioning.Mvc"             Version="8.1.1" />
<PackageReference Include="Asp.Versioning.Mvc.ApiExplorer" Version="8.1.1" />
<PackageReference Include="Microsoft.AspNetCore.OpenApi"    Version="10.0.*" />
<PackageReference Include="Scalar.AspNetCore"               Version="2.*" />
```

Notice there is no `Swashbuckle.AspNetCore`. That's the point.

---

## Wiring it up in Program.cs

This is the entire configuration. No `AddEndpointsApiExplorer()`, no `AddSwaggerGen()`, no `UseSwagger()`.

```csharp
// API Versioning — URL segment style (/api/v1/..., /api/v2/...)
builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion                = new ApiVersion(1);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions                = true;
        options.ApiVersionReader                 = new UrlSegmentApiVersionReader();
    })
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat           = "'v'V";   // → "v1", "v2"
        options.SubstituteApiVersionInUrl = true;
    });

// One OpenAPI document per API version
builder.Services.AddOpenApi("v1", options =>
    options.AddDocumentTransformer<VersionDocumentTransformer>());

builder.Services.AddOpenApi("v2", options =>
    options.AddDocumentTransformer<VersionDocumentTransformer>());

builder.Services.AddControllers();

var app = builder.Build();

// Serves: /openapi/v1.json  and  /openapi/v2.json
app.MapOpenApi();

// Serves: /scalar/v1  and  /scalar/v2
app.MapScalarApiReference(options =>
    options
        .WithTitle("Products API Reference")
        .WithTheme(ScalarTheme.DeepSpace)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient));

app.MapControllers();
app.Run();
```

`MapOpenApi()` and `MapScalarApiReference()` are the two lines that replace four Swashbuckle calls. The rest is standard middleware.

---

## The IOpenApiDocumentTransformer interface

This is the key customisation point and the biggest quality-of-life improvement over the old approach.

In Swashbuckle, injecting metadata meant writing an `IDocumentFilter` or configuring `SwaggerGenOptions` with lambdas. The result was often untestable and hard to follow.

With `IOpenApiDocumentTransformer` you get a clean, injectable class:

```csharp
internal sealed class VersionDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var version = context.DocumentName; // "v1" or "v2"

        document.Info = new OpenApiInfo
        {
            Title       = $"Products API — {version.ToUpperInvariant()}",
            Version     = version,
            Description = version switch
            {
                "v1" => "Initial release. Basic CRUD for the product catalogue.",
                "v2" => "Adds category filtering, stock tracking and a /categories endpoint.",
                _    => string.Empty,
            },
            Contact = new OpenApiContact { Name = "API Team", Email = "api@example.com" },
            License = new OpenApiLicense
            {
                Name = "MIT",
                Url  = new Uri("https://opensource.org/licenses/MIT"),
            },
        };

        return Task.CompletedTask;
    }
}
```

`context.DocumentName` contains the document name you registered (`"v1"`, `"v2"`), so one transformer handles all versions cleanly. Because it's a plain class it's trivial to unit test and can have dependencies injected through the constructor — something you couldn't easily do with Swashbuckle filters.

---

## The versioned controllers

Each version lives in its own namespace and folder. The `[ApiVersion]` attribute is all the framework needs to route and group them correctly.

**V1 — basic CRUD:**

```csharp
[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(_products);

    [HttpGet("{id:int}")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id) { ... }

    // POST, PUT, DELETE ...
}
```

**V2 — adds filtering:**

```csharp
[ApiController]
[ApiVersion(2)]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
    public IActionResult GetAll(
        [FromQuery] string? category,
        [FromQuery] bool inStockOnly = false) { ... }

    // New in v2:
    [HttpGet("categories")]
    [ProducesResponseType<IEnumerable<string>>(StatusCodes.Status200OK)]
    public IActionResult GetCategories() => Ok(...);
}
```

The models evolve in parallel:

```csharp
// V1 — simple
public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
}

// V2 — extended
public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public required string Category { get; set; }
    public int StockQuantity { get; set; }
    public bool IsInStock => StockQuantity > 0; // computed, shows in schema
}
```

---

## XML documentation — still just one property

One thing that hasn't changed: XML doc comments on your controllers and models feed directly into the spec. Enable them in the project file:

```xml
<GenerateDocumentationFile>true</GenerateDocumentationFile>
<NoWarn>$(NoWarn);1591</NoWarn>
```

Then write standard XML comments and they appear in both the raw JSON and the Scalar UI:

```csharp
/// <summary>Returns all products, with optional filters.</summary>
/// <param name="category">Filter by category name (case-insensitive).</param>
/// <param name="inStockOnly">When true, only products with stock > 0 are returned.</param>
/// <response code="200">The list of products.</response>
[HttpGet]
public IActionResult GetAll([FromQuery] string? category, [FromQuery] bool inStockOnly = false)
```

No extra attributes, no extra packages.

---

## What you get at runtime

Start the API and you have four URLs out of the box:

| URL | What it serves |
|---|---|
| `/openapi/v1.json` | OpenAPI 3.1 spec for v1 |
| `/openapi/v2.json` | OpenAPI 3.1 spec for v2 |
| `/scalar/v1` | Scalar interactive UI for v1 |
| `/scalar/v2` | Scalar interactive UI for v2 |

The Scalar UI lets you switch between versions, send real requests with authentication headers, see generated code in C#, Python, curl and more, and persist a request history — none of which Swagger UI does without plugins.

---

## Should you migrate existing projects?

If you're on .NET 9 or 10: yes, and the migration is straightforward.

1. Remove `Swashbuckle.AspNetCore` from your `csproj`
2. Remove `AddEndpointsApiExplorer()`, `AddSwaggerGen()`, `UseSwagger()`, `UseSwaggerUI()`
3. Add `Microsoft.AspNetCore.OpenApi` and `Scalar.AspNetCore`
4. Add `AddOpenApi()`, `MapOpenApi()`, `MapScalarApiReference()`
5. Move any `IDocumentFilter` / `IOperationFilter` logic into an `IOpenApiDocumentTransformer`

For .NET 8 projects, Swashbuckle still works and the new package exists in 8.0.x form, but the transformer interface isn't available until .NET 9. It's a reasonable reason to prioritise the upgrade.

---

## Closing thoughts

The .NET team made the right call building this into the framework. Swashbuckle served the community well for a decade, but a first-party solution means one less thing to keep in sync with framework releases, a cleaner programming model, and a more capable UI in Scalar.

The full source for the project in this post is on GitHub, with both API versions, the transformer, and all the wiring in place. Clone it, run `dotnet run`, and hit `/scalar/v1` — you'll see why Swagger UI feels dated in comparison.
