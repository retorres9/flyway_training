using FlywayTraining.Application.Interfaces;
using FlywayTraining.Infrastructure.Persistence.Context;
using FlywayTraining.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FlywayTraining.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? 
                               throw new InvalidOperationException("Connection string not present");

        services.AddDbContext<FlywayDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }
}