namespace UrbanFood.API.Operations.Application.Errors;

/// <summary>
/// Defines errors that may occur when registering a delivery.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public enum CreateDeliveryError
{
    /// <summary>A required identifier is invalid.</summary>
    InvalidIdentifier,

    /// <summary>The delivery state is invalid.</summary>
    InvalidState,

    /// <summary>The requested rider does not exist.</summary>
    RiderNotFound,

    /// <summary>The requested rider is unavailable.</summary>
    RiderUnavailable,

    /// <summary>The requested customer does not exist.</summary>
    CustomerNotFound,

    /// <summary>The customer already has an active delivery.</summary>
    ActiveDeliveryAlreadyExists
}