using Microsoft.AspNetCore.Mvc;
using UrbanFood.API.Logistics.Application.Errors;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Shared.Application.Patterns;

namespace UrbanFood.API.Logistics.Interfaces.REST.Transform;

/// <summary>
/// Assembles HTTP responses from rider creation results.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class ActionResultFromCreateRiderResultAssembler
{
    /// <summary>
    /// Converts a rider creation result into an HTTP response.
    /// </summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The REST controller.</param>
    /// <param name="getRiderByIdActionName">
    /// The action used to generate the location header.
    /// </param>
    /// <returns>The corresponding HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateRiderResult(
        Result<Rider, CreateRiderError> result,
        ControllerBase controller,
        string getRiderByIdActionName)
    {
        return result switch
        {
            Result<Rider, CreateRiderError>.Success success =>
                controller.CreatedAtAction(
                    getRiderByIdActionName,
                    new { id = success.Value.Id },
                    RiderResourceFromEntityAssembler
                        .ToResourceFromEntity(success.Value)),

            Result<Rider, CreateRiderError>.Failure failure =>
                failure.Error switch
                {
                    CreateRiderError.InvalidVehiclePlate =>
                        controller.Problem(
                            statusCode: StatusCodes.Status400BadRequest,
                            detail:
                                "Vehicle plate must match the format ABC-1234."),

                    CreateRiderError.InvalidDeliveryZone =>
                        controller.Problem(
                            statusCode: StatusCodes.Status400BadRequest,
                            detail:
                                "The delivery zone is invalid."),

                    CreateRiderError.DuplicateVehiclePlate =>
                        controller.Problem(
                            statusCode: StatusCodes.Status409Conflict,
                            detail:
                                "The vehicle plate is already registered."),

                    _ => controller.Problem(
                        statusCode:
                            StatusCodes.Status500InternalServerError,
                        detail:
                            "An unexpected error occurred.")
                },

            _ => controller.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                detail: "An unexpected error occurred.")
        };
    }
}