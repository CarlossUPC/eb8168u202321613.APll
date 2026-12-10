namespace UrbanFood.API.Operations.Domain.Model.ValueObjects;

/// <summary>
/// Defines the supported delivery states.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public enum EDeliveryState
{
    /// <summary>
    /// Represents a pending delivery.
    /// </summary>
    PENDING,

    /// <summary>
    /// Represents a scheduled delivery.
    /// </summary>
    SCHEDULED
}