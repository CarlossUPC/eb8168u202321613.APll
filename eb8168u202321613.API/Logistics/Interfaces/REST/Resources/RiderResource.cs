namespace UrbanFood.API.Logistics.Interfaces.REST.Resources;

/// <summary>
/// Represents rider information returned by the API.
/// </summary>
/// <param name="Id">The rider identifier.</param>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="IsAvailable">The rider availability.</param>
/// <param name="DeliveryZone">The delivery zone.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record RiderResource(
    int Id,
    string VehiclePlate,
    bool IsAvailable,
    string DeliveryZone);