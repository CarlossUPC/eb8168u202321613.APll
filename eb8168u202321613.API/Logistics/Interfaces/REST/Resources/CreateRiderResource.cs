using System.ComponentModel.DataAnnotations;

namespace UrbanFood.API.Logistics.Interfaces.REST.Resources;

/// <summary>
/// Represents the data required to register a rider.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateRiderResource
{
    /// <summary>
    /// Gets the requested vehicle plate.
    /// </summary>
    [Required]
    public string VehiclePlate { get; init; } = string.Empty;

    /// <summary>
    /// Gets the requested rider availability.
    /// </summary>
    [Required]
    public bool? IsAvailable { get; init; }

    /// <summary>
    /// Gets the requested delivery zone.
    /// </summary>
    [Required]
    public string DeliveryZone { get; init; } = string.Empty;
}