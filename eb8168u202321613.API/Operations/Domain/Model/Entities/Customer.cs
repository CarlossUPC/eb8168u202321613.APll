using UrbanFood.API.Shared.Domain.Model.ValueObjects;

namespace UrbanFood.API.Operations.Domain.Model.Entities;

/// <summary>
/// Represents a customer of the UrbanFood platform.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class Customer
{
    /// <summary>
    /// Gets the customer identifier.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Gets the customer first name.
    /// </summary>
    public string FirstName { get; private set; }

    /// <summary>
    /// Gets the customer last name.
    /// </summary>
    public string LastName { get; private set; }

    /// <summary>
    /// Gets the customer delivery zone.
    /// </summary>
    public EDeliveryZone DeliveryZone { get; private set; }

    private Customer()
    {
        FirstName = null!;
        LastName = null!;
    }

    /// <summary>
    /// Initializes a customer with valid personal data.
    /// </summary>
    /// <param name="firstName">The customer first name.</param>
    /// <param name="lastName">The customer last name.</param>
    /// <param name="deliveryZone">The delivery zone.</param>
    public Customer(
        string firstName,
        string lastName,
        EDeliveryZone deliveryZone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        if (!Enum.IsDefined(deliveryZone))
        {
            throw new ArgumentException(
                "Invalid delivery zone.",
                nameof(deliveryZone));
        }

        FirstName = firstName;
        LastName = lastName;
        DeliveryZone = deliveryZone;
    }

    /// <summary>
    /// Creates a customer with a predefined identifier
    /// for database initialization.
    /// </summary>
    /// <param name="id">The predefined identifier.</param>
    /// <param name="firstName">The customer first name.</param>
    /// <param name="lastName">The customer last name.</param>
    /// <param name="deliveryZone">The delivery zone.</param>
    /// <returns>The customer to seed.</returns>
    public static Customer CreateSeed(
        int id,
        string firstName,
        string lastName,
        EDeliveryZone deliveryZone)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        return new Customer(
            firstName,
            lastName,
            deliveryZone)
        {
            Id = id
        };
    }
}