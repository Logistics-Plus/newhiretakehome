using System.ComponentModel.DataAnnotations;
using lp.Interfaces;

namespace lp.Store;

/// <summary>
/// The database store object for an order entity
/// </summary>
public class Order : IEntity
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
    /// An external system reference for use by integration client
    /// </summary>
    /// <example>ORD-000000001</example>
    public string CustomerReference { get; set; }
    /// <summary>
    /// The specified order lines
    /// </summary>

    // relations
    public List<OrderLine> OrderLines { get; set; }
}

