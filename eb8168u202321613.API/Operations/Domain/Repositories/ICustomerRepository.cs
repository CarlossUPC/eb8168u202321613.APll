using UrbanFood.API.Operations.Domain.Model.Entities;
using UrbanFood.API.Shared.Domain.Repositories;

namespace UrbanFood.API.Operations.Domain.Repositories;

/// <summary>
/// Defines persistence operations for customers.
/// </summary>
/// <remarks>Author: u202321613.</remarks>
public interface ICustomerRepository
    : IBaseRepository<Customer>
{
}