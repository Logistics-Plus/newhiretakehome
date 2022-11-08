namespace lp.Models;

/// <summary>
/// The database store object for a product entity
/// </summary>
public class ProductResponse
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