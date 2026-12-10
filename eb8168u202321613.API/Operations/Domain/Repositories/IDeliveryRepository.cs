using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Shared.Domain.Repositories;

namespace UrbanFood.API.Operations.Domain.Repositories;

/// <summary>
/// Defines persistence operations for deliveries.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IDeliveryRepository
    : IBaseRepository<Delivery>
{
    /// <summary>
    /// Checks whether a customer has an active delivery.
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// True if the customer has an active delivery.
    /// </returns>
    Task<bool> ExistsActiveByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken = default);
}