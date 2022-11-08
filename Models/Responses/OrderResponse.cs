namespace lp.Models;

/// <summary>
/// The database store object for an order entity
/// </summary>
public class OrderResponse
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    /// <example>c93ac57d-f910-4179-80c1-14bdd128166d</example>
    public Guid Id { get; set; }
    /// <summary>
    /// Date the product was created (ISO-8601)
    /// </summary>
    /// <example>2022-10-28T14:29:17+00:00</example>
    public DateTime DateCreated { get; set; }
    /// <summary>
    /// An external system reference for use by integration client
    /// </summary>
    /// <example>ORD-000000001</example>
    public string CustomerReference { get; set; }
    /// <summary>
    /// The specified order lines
    /// </summary>
    public List<OrderLineResponse> OrderLines { get; set; }
}

