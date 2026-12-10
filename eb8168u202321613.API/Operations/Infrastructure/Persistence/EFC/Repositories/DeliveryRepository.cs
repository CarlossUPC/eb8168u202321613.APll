using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Operations.Domain.Model.ValueObjects;
using UrbanFood.API.Operations.Domain.Repositories;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Implements persistence operations for deliveries.
/// </summary>
/// <param name="context">The application database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class DeliveryRepository(AppDbContext context)
    : BaseRepository<Delivery>(context), IDeliveryRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsActiveByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Delivery>()
            .AnyAsync(
                delivery =>
                    delivery.CustomerId == customerId &&
                    (delivery.State == EDeliveryState.PENDING ||
                     delivery.State == EDeliveryState.SCHEDULED),
                cancellationToken);
    }
}