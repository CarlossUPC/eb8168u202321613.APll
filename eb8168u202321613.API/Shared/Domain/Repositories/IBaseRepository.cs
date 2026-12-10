namespace UrbanFood.API.Shared.Domain.Repositories;

/// <summary>
/// Defines common persistence operations for repositories.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IBaseRepository<TEntity>
{
    /// <summary>
    /// Adds an entity to the repository.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the add operation.</returns>
    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds an entity by its identifier.
    /// </summary>
    /// <param name="id">The entity identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity or null if not found.</returns>
    Task<TEntity?> FindByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    void Update(TEntity entity);

    /// <summary>
    /// Removes an existing entity.
    /// </summary>
    /// <param name="entity">The entity to remove.</param>
    void Remove(TEntity entity);

    /// <summary>
    /// Retrieves all entities.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of entities.</returns>
    Task<IEnumerable<TEntity>> ListAsync(
        CancellationToken cancellationToken = default);
}