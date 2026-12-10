using UrbanFood.API.Logistics.Application.Services;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.Queries;
using UrbanFood.API.Logistics.Domain.Repositories;

namespace UrbanFood.API.Logistics.Application.Internal.QueryServices;

/// <summary>
/// Handles rider retrieval queries.
/// </summary>
/// <param name="riderRepository">The rider repository.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class RiderQueryService(
    IRiderRepository riderRepository)
    : IRiderQueryService
{
    /// <inheritdoc />
    public async Task<Rider?> Handle(
        GetRiderByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await riderRepository.FindByIdAsync(
            query.Id,
            cancellationToken);
    }
}