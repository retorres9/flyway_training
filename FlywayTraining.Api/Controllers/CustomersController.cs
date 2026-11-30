using FlywayTraining.Application.Interfaces;
using FlywayTraining.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FlywayTraining.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Customer>>> Get(CancellationToken cancellationToken)
    {
        var customers = await _customerService
            .ListCustomers(cancellationToken);

        return Ok(customers);
    }
}