using UrbanFood.API.Logistics.Domain.Model.ValueObjects;
using UrbanFood.API.Shared.Domain.Model.Aggregates.Internal;
using UrbanFood.API.Shared.Domain.Model.ValueObjects;

namespace UrbanFood.API.Logistics.Domain.Model.Aggregates;

/// <summary>
/// Represents a rider in the Logistics bounded context.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class Rider : AggregateRoot
{
    /// <summary>
    /// Gets the rider vehicle plate.
    /// </summary>
    public VehiclePlate VehiclePlate { get; private set; }

    /// <summary>
    /// Indicates whether the rider is available.
    /// </summary>
    public bool IsAvailable { get; private set; }

    /// <summary>
    /// Gets the rider delivery zone.
    /// </summary>
    public EDeliveryZone DeliveryZone { get; private set; }

    private Rider()
    {
        VehiclePlate = null!;
    }

    /// <summary>
    /// Initializes a rider with valid registration data.
    /// </summary>
    /// <param name="vehiclePlate">The vehicle plate.</param>
    /// <param name="isAvailable">The rider availability.</param>
    /// <param name="deliveryZone">The delivery zone.</param>
    public Rider(
        VehiclePlate vehiclePlate,
        bool isAvailable,
        EDeliveryZone deliveryZone)
    {
        ArgumentNullException.ThrowIfNull(vehiclePlate);

        if (!Enum.IsDefined(deliveryZone))
        {
            throw new ArgumentException(
                "Invalid delivery zone.",
                nameof(deliveryZone));
        }

        VehiclePlate = vehiclePlate;
        IsAvailable = isAvailable;
        DeliveryZone = deliveryZone;
    }
}