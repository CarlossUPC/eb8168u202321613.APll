using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Interfaces.REST.Resources;

namespace UrbanFood.API.Logistics.Interfaces.REST.Transform;

/// <summary>
/// Assembles a rider resource from a rider aggregate.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class RiderResourceFromEntityAssembler
{
    /// <summary>
    /// Transforms a rider aggregate into a response resource.
    /// </summary>
    /// <param name="entity">The rider aggregate.</param>
    /// <returns>The corresponding rider resource.</returns>
    public static RiderResource ToResourceFromEntity(
        Rider entity)
    {
        return new RiderResource(
            entity.Id,
            entity.VehiclePlate.Value,
            entity.IsAvailable,
            entity.DeliveryZone.ToString());
    }
}