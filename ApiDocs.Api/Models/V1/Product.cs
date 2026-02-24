namespace ApiDocs.Api.Models.V1;

/// <summary>
/// Represents a product in the catalog (v1).
/// </summary>
public class Product
{
    /// <summary>The unique identifier for the product.</summary>
    public int Id { get; set; }

    /// <summary>The name of the product.</summary>
    public required string Name { get; set; }

    /// <summary>The price of the product in USD.</summary>
    public decimal Price { get; set; }
}

/// <summary>
/// Request body for creating or updating a product (v1).
/// </summary>
public class ProductRequest
{
    /// <summary>The name of the product.</summary>
    public required string Name { get; set; }

    /// <summary>The price of the product in USD.</summary>
    public decimal Price { get; set; }
}
