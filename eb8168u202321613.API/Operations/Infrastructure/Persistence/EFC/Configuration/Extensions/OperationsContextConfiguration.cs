using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Operations.Domain.Model.Entities;

namespace UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Provides the persistence configuration for Operations.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class OperationsContextConfiguration
{
    /// <summary>
    /// Applies the Operations entity mappings.
    /// </summary>
    /// <param name="builder">The EF Core model builder.</param>
    public static void ApplyOperationsConfiguration(
        this ModelBuilder builder)
    {
        builder.Entity<Customer>(entity =>
        {
            entity.HasKey(customer => customer.Id);

            entity.Property(customer => customer.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            entity.Property(customer => customer.FirstName)
                .IsRequired();

            entity.Property(customer => customer.LastName)
                .IsRequired();

            entity.Property(customer => customer.DeliveryZone)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });

        builder.Entity<Delivery>(entity =>
        {
            entity.HasKey(delivery => delivery.Id);

            entity.Property(delivery => delivery.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            entity.Property(delivery => delivery.CustomerId)
                .IsRequired();

            entity.Property(delivery => delivery.RiderId)
                .IsRequired();

            entity.Property(delivery => delivery.ScheduledAt)
                .IsRequired(false);

            entity.Property(delivery => delivery.State)
                .HasConversion<string>()
                .HasMaxLength(9)
                .IsRequired();

            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(delivery => delivery.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(delivery => delivery.CustomerId)
                .IsUnique();
        });
    }
}