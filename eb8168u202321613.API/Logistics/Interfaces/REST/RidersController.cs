using Microsoft.AspNetCore.Mvc;
using UrbanFood.API.Logistics.Application.Services;
using UrbanFood.API.Logistics.Domain.Model.Queries;
using UrbanFood.API.Logistics.Interfaces.REST.Resources;
using UrbanFood.API.Logistics.Interfaces.REST.Transform;

namespace UrbanFood.API.Logistics.Interfaces.REST;

/// <summary>
/// Exposes REST operations for riders.
/// </summary>
/// <param name="riderCommandService">
/// The rider command service.
/// </param>
/// <param name="riderQueryService">
/// The rider query service.
/// </param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
[ApiController]
[Route("api/v1/[controller]")]
public class RidersController(
    IRiderCommandService riderCommandService,
    IRiderQueryService riderQueryService)
    : ControllerBase
{
    /// <summary>
    /// Registers a new rider.
    /// </summary>
    /// <param name="resource">The rider creation data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created rider or an HTTP error.</returns>
    [HttpPost]
    [ProducesResponseType(
        typeof(RiderResource),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateRider(
        [FromBody] CreateRiderResource resource,
        CancellationToken cancellationToken)
    {
        var command =
            CreateRiderCommandFromResourceAssembler
                .ToCommandFromResource(resource);

        var result =
            await riderCommandService.Handle(
                command,
                cancellationToken);

        return ActionResultFromCreateRiderResultAssembler
            .ToActionResultFromCreateRiderResult(
                result,
                this,
                nameof(GetRiderById));
    }

    /// <summary>
    /// Retrieves a rider by identifier.
    /// </summary>
    /// <param name="id">The rider identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested rider or a not found response.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(RiderResource),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRiderById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetRiderByIdQuery(id);

        var rider =
            await riderQueryService.Handle(
                query,
                cancellationToken);

        if (rider is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "The requested rider was not found.");
        }

        var resource =
            RiderResourceFromEntityAssembler
                .ToResourceFromEntity(rider);

        return Ok(resource);
    }
}