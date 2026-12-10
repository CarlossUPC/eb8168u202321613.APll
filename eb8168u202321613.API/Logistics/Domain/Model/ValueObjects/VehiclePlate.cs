using System.Text.RegularExpressions;

namespace UrbanFood.API.Logistics.Domain.Model.ValueObjects;

/// <summary>
/// Represents a validated vehicle registration plate.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public sealed record VehiclePlate
{
    /// <summary>
    /// Gets the vehicle plate value.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Initializes a vehicle plate with a valid format.
    /// </summary>
    /// <param name="value">The vehicle plate string.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the vehicle plate is invalid.
    /// </exception>
    public VehiclePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Vehicle plate is required.",
                nameof(value));
        }

        if (!Regex.IsMatch(
                value,
                @"\A[A-Z]{3}-[0-9]{4}\z"))
        {
            throw new ArgumentException(
                "Vehicle plate must match the format ABC-1234.",
                nameof(value));
        }

        Value = value;
    }
}