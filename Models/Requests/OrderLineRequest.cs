namespace lp.Models;

/// <summary>
/// The http request body object for an order line entity
/// </summary>
public class OrderLineRequest
{
    /// <summary>
    /// The code associated with the product
    /// </summary>
    /// <example>BLKTSHIRT1</example>
    public string ProductCode { get; set; }
    /// <summary>
    /// The number of products requested on this order line
    /// </summary>
    /// <example>2</example>
    public int Quantity { get; set; }
}