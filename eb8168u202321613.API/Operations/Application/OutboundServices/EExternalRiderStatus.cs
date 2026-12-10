namespace UrbanFood.API.Operations.Application.OutboundServices;

/// <summary>
/// Represents the availability status of an external rider.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public enum EExternalRiderStatus
{
    /// <summary>The rider does not exist.</summary>
    NotFound,

    /// <summary>The rider is not available.</summary>
    Unavailable,

    /// <summary>The rider is available.</summary>
    Available
}