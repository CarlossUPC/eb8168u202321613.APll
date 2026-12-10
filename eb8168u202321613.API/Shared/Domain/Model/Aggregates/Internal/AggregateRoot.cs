using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace UrbanFood.API.Shared.Domain.Model.Aggregates.Internal;

/// <summary>
/// Provides identity and audit information for aggregate roots.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public abstract class AggregateRoot : IAuditableEntity
{
    /// <summary>
    /// Gets the aggregate root identifier.
    /// </summary>
    public int Id { get; protected set; }

    /// <inheritdoc />
    public DateTimeOffset? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; set; }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.CreatedDate
    {
        get => CreatedAt;
        set => CreatedAt = value;
    }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.UpdatedDate
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }
}