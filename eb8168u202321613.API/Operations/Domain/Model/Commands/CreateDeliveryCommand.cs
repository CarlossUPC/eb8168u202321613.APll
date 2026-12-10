namespace UrbanFood.API.Operations.Domain.Model.Commands;

/// <summary>
/// Represents a command to register a delivery.
/// </summary>
/// <param name="CustomerId">The customer identifier.</param>
/// <param name="RiderId">The assigned rider identifier.</param>
/// <param name="State">The requested delivery state.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateDeliveryCommand(
    int CustomerId,
    int RiderId,
    string State);