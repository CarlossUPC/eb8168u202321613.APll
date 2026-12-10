namespace UrbanFood.API.Operations.Interfaces.REST.Resources;

/// <summary>
/// Represents delivery information returned by the API.
/// </summary>
/// <param name="Id">The delivery identifier.</param>
/// <param name="CustomerId">The customer identifier.</param>
/// <param name="RiderId">The assigned rider identifier.</param>
/// <param name="ScheduledAt">The scheduled timestamp.</param>
/// <param name="State">The delivery state.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record DeliveryResource(
    int Id,
    int CustomerId,
    int RiderId,
    DateTime? ScheduledAt,
    string State);