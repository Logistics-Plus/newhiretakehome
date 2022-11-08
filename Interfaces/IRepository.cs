namespace lp.Interfaces;

/// <summary>
/// Base interface for a database store repository to create and retrieve a database record
/// </summary>
public interface IRepository<IEntity>
{
    /// <summary>
    /// Method for creating an Entity in the database store
    /// </summary>
    public IEntity Create(IEntity entity);
    /// <summary>
    /// Method for retrieving a list of the desired entity from the database store
    /// </summary>
    public ICollection<IEntity> Get();
    /// <summary>
    /// Method for retrieving an entity from the database store
    /// </summary>
    public IEntity Get(Guid id);
    /// <summary>
    /// Method for checking if an entity already exists based on a required field value from the database store
    /// </summary>
    public bool Exists(string code);
}