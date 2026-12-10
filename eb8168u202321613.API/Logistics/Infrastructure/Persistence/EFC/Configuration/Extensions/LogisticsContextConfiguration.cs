using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.ValueObjects;

namespace UrbanFood.API.Logistics.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Provides the persistence configuration for Logistics.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class LogisticsContextConfiguration
{
    /// <summary>
    /// Applies the Logistics entity mappings.
    /// </summary>
    /// <param name="builder">The EF Core model builder.</param>
    public static void ApplyLogisticsConfiguration(
        this ModelBuilder builder)
    {
        builder.Entity<Rider>(entity =>
        {
            entity.HasKey(rider => rider.Id);

            entity.Property(rider => rider.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            entity.Property(rider => rider.VehiclePlate)
                .HasConversion(
                    plate => plate.Value,
                    value => new VehiclePlate(value))
                .HasMaxLength(8)
                .IsRequired();

            entity.HasIndex(rider => rider.VehiclePlate)
                .IsUnique();

            entity.Property(rider => rider.IsAvailable)
                .IsRequired();

            entity.Property(rider => rider.DeliveryZone)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });
    }
}