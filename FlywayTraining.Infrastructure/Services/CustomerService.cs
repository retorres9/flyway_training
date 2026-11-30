using FlywayTraining.Application.Interfaces;
using FlywayTraining.Domain;
using FlywayTraining.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FlywayTraining.Infrastructure.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly FlywayDbContext _dbContext;

    public CustomerService(FlywayDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<IReadOnlyList<Customer>> ListCustomers(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers.AsNoTracking()
            .Select(x => new Customer
                {
                    Id= x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    DateOfBirth = x.DateOfBirth,
                }
            ).ToListAsync<Customer>(cancellationToken);
    }
}