namespace UrbanFood.API.Logistics.Domain.Model.Commands;

/// <summary>
/// Represents a command to register a rider.
/// </summary>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="IsAvailable">The rider availability.</param>
/// <param name="DeliveryZone">The requested delivery zone.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateRiderCommand(
    string VehiclePlate,
    bool IsAvailable,
    string DeliveryZone);