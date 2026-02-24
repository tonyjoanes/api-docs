using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ApiDocs.Api.Models.V1;

namespace ApiDocs.Api.Controllers.V1;

/// <summary>
/// Manages the product catalog — version 1.
/// </summary>
[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products =
    [
        new Product { Id = 1, Name = "Wireless Keyboard",  Price = 49.99m },
        new Product { Id = 2, Name = "USB-C Hub",          Price = 34.99m },
        new Product { Id = 3, Name = "Mechanical Pencil",  Price = 9.99m  },
    ];

    /// <summary>Returns all products.</summary>
    /// <returns>A list of products.</returns>
    /// <response code="200">The list of products.</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(_products);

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
            Id   = _products.Max(p => p.Id) + 1,
            Name  = request.Name,
            Price = request.Price,
        };
        _products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id, version = "1" }, product);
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

        product.Name  = request.Name;
        product.Price = request.Price;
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
