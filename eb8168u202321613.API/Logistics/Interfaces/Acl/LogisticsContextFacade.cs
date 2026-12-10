using UrbanFood.API.Logistics.Application.Acl;
using UrbanFood.API.Logistics.Application.Services;
using UrbanFood.API.Logistics.Domain.Model.Queries;

namespace UrbanFood.API.Logistics.Interfaces.Acl;

/// <summary>
/// Exposes Logistics capabilities to other bounded contexts.
/// </summary>
/// <param name="riderQueryService">The rider query service.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class LogisticsContextFacade(
    IRiderQueryService riderQueryService)
    : ILogisticsContextFacade
{
    /// <inheritdoc />
    public async Task<bool?> FetchRiderAvailabilityByIdAsync(
        int riderId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetRiderByIdQuery(riderId);

        var rider = await riderQueryService.Handle(
            query,
            cancellationToken);

        return rider?.IsAvailable;
    }
}