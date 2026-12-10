using Microsoft.EntityFrameworkCore;
using UrbanFood.API.Operations.Domain.Model.Entities;
using UrbanFood.API.Shared.Domain.Model.ValueObjects;

namespace UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Configuration.Seeders;

/// <summary>
/// Initializes the customers required by UrbanFood.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class CustomerSeeder
{
    private static readonly
        (int Id, string FirstName, string LastName,
            EDeliveryZone Zone)[] Customers =
    [
        (1, "Carla", "Rojas", EDeliveryZone.LIMA_NORTE),
        (2, "Luis", "Gutiérrez", EDeliveryZone.LIMA_OESTE),
        (3, "Ana", "Torres", EDeliveryZone.CALLAO)
    ];

    /// <summary>
    /// Seeds missing customers synchronously.
    /// </summary>
    /// <param name="context">The database context.</param>
    public static void Seed(DbContext context)
    {
        foreach (var data in Customers)
        {
            if (context.Set<Customer>()
                .Any(customer => customer.Id == data.Id))
            {
                continue;
            }

            context.Set<Customer>().Add(
                Customer.CreateSeed(
                    data.Id,
                    data.FirstName,
                    data.LastName,
                    data.Zone));
        }

        context.SaveChanges();
    }

    /// <summary>
    /// Seeds missing customers asynchronously.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the seeding operation.</returns>
    public static async Task SeedAsync(
        DbContext context,
        CancellationToken cancellationToken)
    {
        foreach (var data in Customers)
        {
            if (await context.Set<Customer>()
                .AnyAsync(
                    customer => customer.Id == data.Id,
                    cancellationToken))
            {
                continue;
            }

            context.Set<Customer>().Add(
                Customer.CreateSeed(
                    data.Id,
                    data.FirstName,
                    data.LastName,
                    data.Zone));
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}