using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace UrbanFood.API.Shared.Domain.Model;

/// <summary>
/// Defines the audit properties required by UrbanFood.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IAuditableEntity : IEntityWithCreatedUpdatedDate
{
    /// <summary>
    /// Gets or sets the entity creation timestamp.
    /// </summary>
    DateTimeOffset? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the last update timestamp.
    /// </summary>
    DateTimeOffset? UpdatedAt { get; set; }
}