namespace UrbanFood.API.Logistics.Application.Acl;

/// <summary>
/// Defines the public capabilities of the Logistics bounded context.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface ILogisticsContextFacade
{
    /// <summary>
    /// Retrieves the availability of a rider.
    /// </summary>
    /// <param name="riderId">The rider identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// True if available, false if unavailable,
    /// or null if the rider does not exist.
    /// </returns>
    Task<bool?> FetchRiderAvailabilityByIdAsync(
        int riderId,
        CancellationToken cancellationToken = default);
}