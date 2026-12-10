using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.ValueObjects;
using UrbanFood.API.Logistics.Domain.Repositories;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace UrbanFood.API.Logistics.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Implements persistence operations for riders.
/// </summary>
/// <param name="context">The application database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class RiderRepository(AppDbContext context)
    : BaseRepository<Rider>(context), IRiderRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByVehiclePlateAsync(
        VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Rider>()
            .AnyAsync(
                rider => rider.VehiclePlate == vehiclePlate,
                cancellationToken);
    }
}