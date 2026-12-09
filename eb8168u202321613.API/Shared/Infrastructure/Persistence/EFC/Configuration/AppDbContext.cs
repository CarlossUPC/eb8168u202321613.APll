using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// Represents the UrbanFood database context.
/// </summary>
/// <param name="options">The database context options.</param>
/// <remarks>Author: u202321613.</remarks>
public class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(
        DbContextOptionsBuilder builder)
    {
        base.OnConfiguring(builder);

        builder.AddCreatedUpdatedInterceptor();
    }

    /// <inheritdoc />
    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.UseSnakeCaseNamingConvention();
    }
}