using UrbanFood.API.Shared.Domain.Repositories;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Coordinates database persistence operations.
/// </summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class UnitOfWork(AppDbContext context)
    : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(
        CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}