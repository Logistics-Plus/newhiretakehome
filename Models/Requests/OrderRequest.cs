namespace lp.Models;

/// <summary>
/// The http request body object for an order entity
/// </summary>
public class OrderRequest
{
    /// <summary>
    /// An external system reference for use by integration client
    /// </summary>
    /// <example>ORD-000000001</example>
    public string CustomerReference { get; set; }
    /// <summary>
    /// The specified order lines
    /// </summary>
    public List<OrderLineRequest> OrderLine { get; set; } = new();
}