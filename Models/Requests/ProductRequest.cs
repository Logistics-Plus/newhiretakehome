namespace lp.Models;

/// <summary>
/// The http request body object for a product entity
/// </summary>
public class ProductRequest
{
    /// <summary>
    /// The code associated with the product.
    /// </summary>
    /// <example>BLKTSHIRT1</example>
    public string Code { get; set; }
    /// <summary>
    /// a description of the product
    /// </summary>
    /// <example>Black T-shirt with pink logo</example>
    public string Description { get; set; }
}