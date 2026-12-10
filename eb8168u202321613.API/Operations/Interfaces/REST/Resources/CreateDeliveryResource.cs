using System.ComponentModel.DataAnnotations;

namespace UrbanFood.API.Operations.Interfaces.REST.Resources;

/// <summary>
/// Represents the data required to register a delivery.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateDeliveryResource
{
    /// <summary>
    /// Gets the requested customer identifier.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int CustomerId { get; init; }

    /// <summary>
    /// Gets the requested delivery state.
    /// </summary>
    [Required]
    public string State { get; init; } = string.Empty;
}