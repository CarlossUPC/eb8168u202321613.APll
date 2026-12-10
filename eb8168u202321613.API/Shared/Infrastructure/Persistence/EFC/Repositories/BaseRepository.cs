using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Shared.Domain.Repositories;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Provides common persistence operations for entities.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="context">The database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class BaseRepository<TEntity>(AppDbContext context)
    : IBaseRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Gets the database context available to derived repositories.
    /// </summary>
    protected readonly AppDbContext Context = context;

    /// <inheritdoc />
    public async Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        await Context.Set<TEntity>()
            .AddAsync(entity, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity?> FindByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .FindAsync([id], cancellationToken);
    }

    /// <inheritdoc />
    public void Update(TEntity entity)
    {
        Context.Set<TEntity>().Update(entity);
    }

    /// <inheritdoc />
    public void Remove(TEntity entity)
    {
        Context.Set<TEntity>().Remove(entity);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TEntity>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .ToListAsync(cancellationToken);
    }
}