using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Infrastructure.Persistence.EFC.Configuration.Extensions;
using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions;
using UrbanFood.API.Shared.Domain.Model.Aggregates.Internal;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// Represents the UrbanFood database context.
/// </summary>
/// <param name="options">The database context options.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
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

        builder.ApplyLogisticsConfiguration();
        builder.ApplyOperationsConfiguration();

        ConfigureAudit(builder.Entity<Rider>());
        ConfigureAudit(builder.Entity<Delivery>());

        builder.Entity<Delivery>()
            .HasOne<Rider>()
            .WithMany()
            .HasForeignKey(delivery => delivery.RiderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.UseSnakeCaseNamingConvention();
    }

    /// <summary>
    /// Configures UTC audit timestamps for aggregate roots.
    /// </summary>
    /// <typeparam name="T">The aggregate root type.</typeparam>
    /// <param name="entity">The entity configuration builder.</param>
    private static void ConfigureAudit<T>(
        EntityTypeBuilder<T> entity)
        where T : AggregateRoot
    {
        var converter =
            new ValueConverter<DateTimeOffset, DateTime>(
                value => value.UtcDateTime,
                value => new DateTimeOffset(
                    DateTime.SpecifyKind(
                        value,
                        DateTimeKind.Utc)));

        entity.Property(item => item.CreatedAt)
            .HasConversion(converter)
            .HasColumnType("datetime(6)");

        entity.Property(item => item.UpdatedAt)
            .HasConversion(converter)
            .HasColumnType("datetime(6)");
    }
}