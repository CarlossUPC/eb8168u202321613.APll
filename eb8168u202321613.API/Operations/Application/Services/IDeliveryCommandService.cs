using UrbanFood.API.Operations.Application.Errors;
using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Operations.Domain.Model.Commands;
using UrbanFood.API.Shared.Application.Patterns;

namespace UrbanFood.API.Operations.Application.Services;

/// <summary>
/// Defines command operations for deliveries.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IDeliveryCommandService
{
    /// <summary>
    /// Handles a delivery creation command.
    /// </summary>
    /// <param name="command">The creation command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// The registered delivery or the corresponding creation error.
    /// </returns>
    Task<Result<Delivery, CreateDeliveryError>> Handle(
        CreateDeliveryCommand command,
        CancellationToken cancellationToken = default);
}