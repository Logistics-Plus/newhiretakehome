using System.ComponentModel.DataAnnotations;
using lp.Interfaces;

namespace lp.Store;

/// <summary>
/// The database store object for a product entity
/// </summary>
public class Product : IEntity
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    /// <example>635be73e64532519463a11cf</example>
    [Key]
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