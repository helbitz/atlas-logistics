using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Customers.Commands.CreateCustomer;
using Atlas.Application.Features.Customers.Queries.GetCustomers;
using Atlas.Application.Features.Customers.Queries.GetCustomerById;

namespace Atlas.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CustomersController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCustomers([FromQuery] GetCustomersQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomer(long id)
    {
        var customer = await mediator.Send(new GetCustomerByIdQuery(id));
        return Ok(new { success = true, data = customer });
    }

    [HttpPost]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetCustomer), new { id }, new { success = true, customerId = id });
    }
}
