using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.Queries;

namespace UrbanFood.API.Logistics.Application.Services;

/// <summary>
/// Defines query operations for riders.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IRiderQueryService
{
    /// <summary>
    /// Retrieves a rider by identifier.
    /// </summary>
    /// <param name="query">The rider query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The rider or null if not found.</returns>
    Task<Rider?> Handle(
        GetRiderByIdQuery query,
        CancellationToken cancellationToken = default);
}