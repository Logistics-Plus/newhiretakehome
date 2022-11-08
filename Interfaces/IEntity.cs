namespace lp.Interfaces;

/// <summary>
/// Base interface for a database store entity
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    /// <example>c93ac57d-f910-4179-80c1-14bdd128166d</example>
    public Guid Id { get; set; }
    /// <summary>
    /// Date the product was created
    /// </summary>
    /// <example>2022-10-28T14:29:17+00:00</example>
    public DateTime DateCreated { get; set; }
}
