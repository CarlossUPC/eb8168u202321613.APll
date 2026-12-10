namespace UrbanFood.API.Logistics.Application.Errors;

/// <summary>
/// Defines the possible errors when registering a rider.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public enum CreateRiderError
{
    /// <summary>
    /// The vehicle plate has an invalid format.
    /// </summary>
    InvalidVehiclePlate,

    /// <summary>
    /// The requested delivery zone is invalid.
    /// </summary>
    InvalidDeliveryZone,

    /// <summary>
    /// The vehicle plate is already registered.
    /// </summary>
    DuplicateVehiclePlate
}