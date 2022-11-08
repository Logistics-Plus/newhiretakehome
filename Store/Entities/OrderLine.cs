using System.ComponentModel.DataAnnotations;
using lp.Interfaces;

namespace lp.Store;

/// <summary>
/// The database store object for an order line entity
/// </summary>
public class OrderLine : IEntity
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
    /// The code associated with the product
    /// </summary>
    /// <example>BLKTSHIRT1</example>
    public string ProductCode
    { get; set; }
    /// <summary>
    /// The number of products requested on this order line
    /// </summary>
    /// <example>2</example>
    public int Quantity { get; set; }

    // relations
    public Order Order { get; set; }
    public Guid OrderId { get; set; }
}

