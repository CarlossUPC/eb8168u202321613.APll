using UrbanFood.API.Operations.Domain.Model.ValueObjects;
using UrbanFood.API.Shared.Domain.Model.Aggregates.Internal;

namespace UrbanFood.API.Operations.Domain.Model.Aggregates;

/// <summary>
/// Represents a delivery in the Operations bounded context.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class Delivery : AggregateRoot
{
    /// <summary>
    /// Gets the customer identifier.
    /// </summary>
    public int CustomerId { get; private set; }

    /// <summary>
    /// Gets the assigned rider identifier.
    /// </summary>
    public int RiderId { get; private set; }

    /// <summary>
    /// Gets the scheduled delivery timestamp.
    /// </summary>
    public DateTime? ScheduledAt { get; private set; }

    /// <summary>
    /// Gets the delivery state.
    /// </summary>
    public EDeliveryState State { get; private set; }

    private Delivery()
    {
    }

    /// <summary>
    /// Initializes a delivery with valid assignment data.
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="riderId">The rider identifier.</param>
    /// <param name="state">The delivery state.</param>
    public Delivery(
        int customerId,
        int riderId,
        EDeliveryState state)
    {
        if (customerId <= 0)
        {
            throw new ArgumentException(
                "Customer identifier must be positive.",
                nameof(customerId));
        }

        if (riderId <= 0)
        {
            throw new ArgumentException(
                "Rider identifier must be positive.",
                nameof(riderId));
        }

        if (!Enum.IsDefined(state))
        {
            throw new ArgumentException(
                "Invalid delivery state.",
                nameof(state));
        }

        CustomerId = customerId;
        RiderId = riderId;
        State = state;

        ScheduledAt = state == EDeliveryState.SCHEDULED
            ? DateTime.UtcNow
            : null;
    }
}