using FlywayTraining.Domain;

namespace FlywayTraining.Application.Interfaces;

public interface ICustomerService
{
    public Task<IReadOnlyList<Customer>> ListCustomers(CancellationToken cancellationToken);
}