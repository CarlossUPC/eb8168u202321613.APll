using Microsoft.AspNetCore.Mvc;
using UrbanFood.API.Operations.Application.Services;
using UrbanFood.API.Operations.Interfaces.REST.Resources;
using UrbanFood.API.Operations.Interfaces.REST.Transform;

namespace UrbanFood.API.Operations.Interfaces.REST;

/// <summary>
/// Exposes delivery registration operations for riders.
/// </summary>
/// <param name="deliveryCommandService">
/// The delivery command service.
/// </param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
[ApiController]
[Route("api/v1/riders/{riderId:int}/deliveries")]
public class RiderDeliveriesController(
    IDeliveryCommandService deliveryCommandService)
    : ControllerBase
{
    /// <summary>
    /// Registers a delivery for an available rider.
    /// </summary>
    /// <param name="riderId">The assigned rider identifier.</param>
    /// <param name="resource">The delivery creation data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created delivery or an HTTP error.</returns>
    [HttpPost]
    [ProducesResponseType(
        typeof(DeliveryResource),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateDelivery(
        [FromRoute] int riderId,
        [FromBody] CreateDeliveryResource resource,
        CancellationToken cancellationToken)
    {
        var command =
            CreateDeliveryCommandFromResourceAssembler
                .ToCommandFromResource(
                    resource,
                    riderId);

        var result =
            await deliveryCommandService.Handle(
                command,
                cancellationToken);

        return ActionResultFromCreateDeliveryResultAssembler
            .ToActionResultFromCreateDeliveryResult(
                result,
                this);
    }
}