using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.ValueObjects;
using UrbanFood.API.Shared.Domain.Repositories;

namespace UrbanFood.API.Logistics.Domain.Repositories;

/// <summary>
/// Defines persistence operations for riders.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IRiderRepository
    : IBaseRepository<Rider>
{
    /// <summary>
    /// Checks whether a vehicle plate already exists.
    /// </summary>
    /// <param name="vehiclePlate">The vehicle plate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// True if the vehicle plate is already registered.
    /// </returns>
    Task<bool> ExistsByVehiclePlateAsync(
        VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default);
}