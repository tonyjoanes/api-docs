using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ApiDocs.Api.Models.V2;

namespace ApiDocs.Api.Controllers.V2;

/// <summary>
/// Manages the product catalog — version 2.
/// </summary>
/// <remarks>
/// v2 adds <c>category</c> and <c>stockQuantity</c> fields, plus filtering by
/// category and stock status.
/// </remarks>
[ApiController]
[ApiVersion(2)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products =
    [
        new Product { Id = 1, Name = "Wireless Keyboard",  Price = 49.99m, Category = "Peripherals", StockQuantity = 15 },
        new Product { Id = 2, Name = "USB-C Hub",          Price = 34.99m, Category = "Peripherals", StockQuantity = 0  },
        new Product { Id = 3, Name = "Mechanical Pencil",  Price = 9.99m,  Category = "Stationery",  StockQuantity = 200 },
        new Product { Id = 4, Name = "Standing Desk",      Price = 399.00m,Category = "Furniture",   StockQuantity = 3  },
    ];

    /// <summary>Returns all products, with optional filters.</summary>
    /// <param name="category">Filter by category name (case-insensitive).</param>
    /// <param name="inStockOnly">When <c>true</c>, only products with stock > 0 are returned.</param>
    /// <returns>A filtered list of products.</returns>
    /// <response code="200">The list of products.</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
    public IActionResult GetAll([FromQuery] string? category, [FromQuery] bool inStockOnly = false)
    {
        var query = _products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (inStockOnly)
            query = query.Where(p => p.IsInStock);

        return Ok(query);
    }

    /// <summary>Returns a single product by ID.</summary>
    /// <param name="id">The product identifier.</param>
    /// <returns>The requested product.</returns>
    /// <response code="200">Product found.</response>
    /// <response code="404">No product with the given ID exists.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>Returns all distinct product categories.</summary>
    /// <returns>A list of category names.</returns>
    /// <response code="200">The list of categories.</response>
    [HttpGet("categories")]
    [ProducesResponseType<IEnumerable<string>>(StatusCodes.Status200OK)]
    public IActionResult GetCategories() =>
        Ok(_products.Select(p => p.Category).Distinct().Order());

    /// <summary>Creates a new product.</summary>
    /// <param name="request">The product details.</param>
    /// <returns>The newly created product.</returns>
    /// <response code="201">Product created successfully.</response>
    [HttpPost]
    [ProducesResponseType<Product>(StatusCodes.Status201Created)]
    public IActionResult Create([FromBody] ProductRequest request)
    {
        var product = new Product
        {
            Id            = _products.Max(p => p.Id) + 1,
            Name          = request.Name,
            Price         = request.Price,
            Category      = request.Category,
            StockQuantity = request.StockQuantity,
        };
        _products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id, version = "2" }, product);
    }

    /// <summary>Updates an existing product.</summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="request">The updated product details.</param>
    /// <response code="204">Update applied.</response>
    /// <response code="404">No product with the given ID exists.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] ProductRequest request)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return NotFound();

        product.Name          = request.Name;
        product.Price         = request.Price;
        product.Category      = request.Category;
        product.StockQuantity = request.StockQuantity;
        return NoContent();
    }

    /// <summary>Deletes a product.</summary>
    /// <param name="id">The product identifier.</param>
    /// <response code="204">Product deleted.</response>
    /// <response code="404">No product with the given ID exists.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return NotFound();

        _products.Remove(product);
        return NoContent();
    }
}
