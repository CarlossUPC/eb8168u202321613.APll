using UrbanFood.API.Logistics.Application.Errors;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.Commands;
using UrbanFood.API.Shared.Application.Patterns;

namespace UrbanFood.API.Logistics.Application.Services;

/// <summary>
/// Defines command operations for riders.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IRiderCommandService
{
    /// <summary>
    /// Handles the creation of a rider.
    /// </summary>
    /// <param name="command">The creation command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// The created rider or the corresponding creation error.
    /// </returns>
    Task<Result<Rider, CreateRiderError>> Handle(
        CreateRiderCommand command,
        CancellationToken cancellationToken = default);
}