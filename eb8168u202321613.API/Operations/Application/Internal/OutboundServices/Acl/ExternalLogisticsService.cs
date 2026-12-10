using UrbanFood.API.Logistics.Application.Acl;
using UrbanFood.API.Operations.Application.OutboundServices;

namespace UrbanFood.API.Operations.Application.Internal.OutboundServices.Acl;

/// <summary>
/// Adapts Logistics capabilities to the Operations bounded context.
/// </summary>
/// <param name="logisticsContextFacade">
/// The public Logistics context facade.
/// </param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class ExternalLogisticsService(
    ILogisticsContextFacade logisticsContextFacade)
    : IExternalLogisticsService
{
    /// <inheritdoc />
    public async Task<EExternalRiderStatus> FetchRiderStatusByIdAsync(
        int riderId,
        CancellationToken cancellationToken = default)
    {
        var availability =
            await logisticsContextFacade
                .FetchRiderAvailabilityByIdAsync(
                    riderId,
                    cancellationToken);

        return availability switch
        {
            true => EExternalRiderStatus.Available,

            false => EExternalRiderStatus.Unavailable,

            null => EExternalRiderStatus.NotFound
        };
    }
}