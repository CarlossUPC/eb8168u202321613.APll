namespace UrbanFood.API.Shared.Domain.Repositories;

/// <summary>
/// Defines the contract for coordinating persistence operations.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IUnitOfWork
{
    /// <summary>
    /// Persists all pending database changes.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the persistence operation.</returns>
    Task CompleteAsync(
        CancellationToken cancellationToken = default);
}