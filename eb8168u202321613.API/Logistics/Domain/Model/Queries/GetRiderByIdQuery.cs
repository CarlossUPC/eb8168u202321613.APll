namespace UrbanFood.API.Logistics.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve a rider by identifier.
/// </summary>
/// <param name="Id">The rider identifier.</param>
/// <remarks>Author: u202321613.</remarks>
public record GetRiderByIdQuery(int Id);