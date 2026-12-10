using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Operations.Interfaces.REST.Resources;

namespace UrbanFood.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles a delivery resource from a delivery aggregate.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class DeliveryResourceFromEntityAssembler
{
    /// <summary>
    /// Transforms a delivery aggregate into a response resource.
    /// </summary>
    /// <param name="entity">The delivery aggregate.</param>
    /// <returns>The corresponding delivery resource.</returns>
    public static DeliveryResource ToResourceFromEntity(
        Delivery entity)
    {
        return new DeliveryResource(
            entity.Id,
            entity.CustomerId,
            entity.RiderId,
            entity.ScheduledAt,
            entity.State.ToString());
    }
}