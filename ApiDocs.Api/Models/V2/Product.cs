namespace ApiDocs.Api.Models.V2;

/// <summary>
/// Represents a product in the catalog (v2).
/// </summary>
/// <remarks>
/// v2 extends the v1 product model with stock quantity, category, and a
/// computed <c>IsInStock</c> flag.
/// </remarks>
public class Product
{
    /// <summary>The unique identifier for the product.</summary>
    public int Id { get; set; }

    /// <summary>The name of the product.</summary>
    public required string Name { get; set; }

    /// <summary>The price of the product in USD.</summary>
    public decimal Price { get; set; }

    /// <summary>The product category.</summary>
    public required string Category { get; set; }

    /// <summary>Number of units currently in stock.</summary>
    public int StockQuantity { get; set; }

    /// <summary>Whether the product is currently available to purchase.</summary>
    public bool IsInStock => StockQuantity > 0;
}

/// <summary>
/// Request body for creating or updating a product (v2).
/// </summary>
public class ProductRequest
{
    /// <summary>The name of the product.</summary>
    public required string Name { get; set; }

    /// <summary>The price of the product in USD.</summary>
    public decimal Price { get; set; }

    /// <summary>The product category.</summary>
    public required string Category { get; set; }

    /// <summary>Number of units currently in stock.</summary>
    public int StockQuantity { get; set; }
}
