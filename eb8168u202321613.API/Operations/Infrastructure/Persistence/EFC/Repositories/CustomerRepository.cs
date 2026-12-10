using UrbanFood.API.Operations.Domain.Model.Entities;
using UrbanFood.API.Operations.Domain.Repositories;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Implements persistence operations for customers.
/// </summary>
/// <param name="context">The application database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class CustomerRepository(AppDbContext context)
    : BaseRepository<Customer>(context), ICustomerRepository
{
}