using UrbanFood.API.Operations.Domain.Model.Commands;
using UrbanFood.API.Operations.Interfaces.REST.Resources;

namespace UrbanFood.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles a delivery creation command from a REST resource.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class CreateDeliveryCommandFromResourceAssembler
{
    /// <summary>
    /// Transforms a resource and rider identifier into a command.
    /// </summary>
    /// <param name="resource">The delivery creation resource.</param>
    /// <param name="riderId">The rider identifier from the route.</param>
    /// <returns>The corresponding creation command.</returns>
    public static CreateDeliveryCommand ToCommandFromResource(
        CreateDeliveryResource resource,
        int riderId)
    {
        return new CreateDeliveryCommand(
            resource.CustomerId,
            riderId,
            resource.State);
    }
}