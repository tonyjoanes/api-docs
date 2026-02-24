# .NET API Documentation Demo

A sample multi-version ASP.NET Core API demonstrating the **modern .NET 9/10 approach** to API documentation — no Swashbuckle, no NSwag.

## What's in here

| Package | Role |
|---|---|
| `Microsoft.AspNetCore.OpenApi` | Built-in OpenAPI 3.1 document generation |
| `Scalar.AspNetCore` | Modern interactive API reference UI |
| `Asp.Versioning.Mvc` | URL-segment API versioning |
| `Asp.Versioning.Mvc.ApiExplorer` | Bridges versioning metadata to OpenAPI |

## Why not Swagger / Swashbuckle?

`Swashbuckle.AspNetCore` has been the community default for years, but in .NET 9 Microsoft shipped a first-party OpenAPI integration directly in the framework. Key advantages:

- Zero third-party dependency for spec generation
- OpenAPI 3.1 support (Swashbuckle targets 3.0)
- `IOpenApiDocumentTransformer` for clean, testable document customisation
- Scalar UI is actively maintained and has a far richer UX than Swagger UI

## Project structure

```
ApiDocs.Api/
├── Controllers/
│   ├── V1/ProductsController.cs   # v1 — basic CRUD
│   └── V2/ProductsController.cs   # v2 — adds category & stock filtering
├── Models/
│   ├── V1/Product.cs
│   └── V2/Product.cs              # adds Category, StockQuantity, IsInStock
├── OpenApi/
│   └── VersionDocumentTransformer.cs  # IOpenApiDocumentTransformer impl
└── Program.cs                     # DI + middleware wiring
```

## Running locally

```bash
dotnet run --project ApiDocs.Api
```

| URL | Description |
|---|---|
| `/openapi/v1.json` | Raw OpenAPI 3.1 spec for v1 |
| `/openapi/v2.json` | Raw OpenAPI 3.1 spec for v2 |
| `/scalar/v1` | Scalar UI for v1 |
| `/scalar/v2` | Scalar UI for v2 |

## How the OpenAPI generation works

```csharp
// Program.cs — one call per API version, no Swashbuckle needed
builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer<VersionDocumentTransformer>();
});

// Serves /openapi/v1.json and /openapi/v2.json
app.MapOpenApi();

// Scalar replaces Swagger UI
app.MapScalarApiReference(options =>
    options.WithTheme(ScalarTheme.DeepSpace));
```

The `VersionDocumentTransformer` implements `IOpenApiDocumentTransformer` — a clean interface introduced in .NET 9 for enriching the generated document (title, description, contact, licence, etc.) without any reflection hacks.

## API versions

### v1 — `GET /api/v1/products`

Basic product catalogue: `Id`, `Name`, `Price`.

### v2 — `GET /api/v2/products`

Extended catalogue: adds `Category`, `StockQuantity`, computed `IsInStock`.
New endpoints: `GET /api/v2/products/categories`, query params `?category=` and `?inStockOnly=true`.
