namespace UrbanFood.API.Operations.Application.OutboundServices;

/// <summary>
/// Defines the external Logistics capabilities required by Operations.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IExternalLogisticsService
{
    /// <summary>
    /// Retrieves the status of an external rider.
    /// </summary>
    /// <param name="riderId">The rider identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The external rider status.</returns>
    Task<EExternalRiderStatus> FetchRiderStatusByIdAsync(
        int riderId,
        CancellationToken cancellationToken = default);
}