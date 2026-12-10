using UrbanFood.API.Logistics.Domain.Model.Commands;
using UrbanFood.API.Logistics.Interfaces.REST.Resources;

namespace UrbanFood.API.Logistics.Interfaces.REST.Transform;

/// <summary>
/// Assembles a rider creation command from a resource.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class CreateRiderCommandFromResourceAssembler
{
    /// <summary>
    /// Transforms a rider resource into a creation command.
    /// </summary>
    /// <param name="resource">The creation resource.</param>
    /// <returns>The corresponding creation command.</returns>
    public static CreateRiderCommand ToCommandFromResource(
        CreateRiderResource resource)
    {
        return new CreateRiderCommand(
            resource.VehiclePlate,
            resource.IsAvailable ??
            throw new ArgumentException(
                "Availability is required.",
                nameof(resource)),
            resource.DeliveryZone);
    }
}