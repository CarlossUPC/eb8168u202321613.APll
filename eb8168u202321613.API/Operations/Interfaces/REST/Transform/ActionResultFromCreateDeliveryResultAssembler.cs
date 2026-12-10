using Microsoft.AspNetCore.Mvc;
using UrbanFood.API.Operations.Application.Errors;
using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Shared.Application.Patterns;

namespace UrbanFood.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles HTTP responses from delivery creation results.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class ActionResultFromCreateDeliveryResultAssembler
{
    /// <summary>
    /// Converts a delivery creation result into an HTTP response.
    /// </summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The REST controller.</param>
    /// <returns>The corresponding HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateDeliveryResult(
        Result<Delivery, CreateDeliveryError> result,
        ControllerBase controller)
    {
        return result switch
        {
            Result<Delivery, CreateDeliveryError>.Success success =>
                controller.StatusCode(
                    StatusCodes.Status201Created,
                    DeliveryResourceFromEntityAssembler
                        .ToResourceFromEntity(success.Value)),

            Result<Delivery, CreateDeliveryError>.Failure failure =>
                failure.Error switch
                {
                    CreateDeliveryError.InvalidIdentifier =>
                        controller.Problem(
                            statusCode:
                                StatusCodes.Status400BadRequest,
                            detail:
                                "Customer and rider identifiers must be positive."),

                    CreateDeliveryError.InvalidState =>
                        controller.Problem(
                            statusCode:
                                StatusCodes.Status400BadRequest,
                            detail:
                                "Delivery state must be PENDING or SCHEDULED."),

                    CreateDeliveryError.RiderNotFound =>
                        controller.Problem(
                            statusCode:
                                StatusCodes.Status404NotFound,
                            detail:
                                "The requested rider was not found."),

                    CreateDeliveryError.RiderUnavailable =>
                        controller.Problem(
                            statusCode:
                                StatusCodes.Status409Conflict,
                            detail:
                                "The requested rider is not available."),

                    CreateDeliveryError.CustomerNotFound =>
                        controller.Problem(
                            statusCode:
                                StatusCodes.Status404NotFound,
                            detail:
                                "The requested customer was not found."),

                    CreateDeliveryError.ActiveDeliveryAlreadyExists =>
                        controller.Problem(
                            statusCode:
                                StatusCodes.Status409Conflict,
                            detail:
                                "The customer already has an active delivery."),

                    _ => controller.Problem(
                        statusCode:
                            StatusCodes.Status500InternalServerError,
                        detail:
                            "An unexpected error occurred.")
                },

            _ => controller.Problem(
                statusCode:
                    StatusCodes.Status500InternalServerError,
                detail: "An unexpected error occurred.")
        };
    }
}