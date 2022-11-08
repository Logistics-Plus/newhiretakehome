namespace lp.Models;

/// <summary>
/// The database store object for an order line entity
/// </summary>
public class OrderLineResponse
{
    public string ProductCode
    { get; set; }
    /// <summary>
    /// The number of products requested on this order line
    /// </summary>
    /// <example>2</example>
    public int Quantity { get; set; }
}

