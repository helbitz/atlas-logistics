using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Users.Commands.UpdateProfile;
using Atlas.Application.Features.Users.Queries.GetProfile;

namespace Atlas.API.Controllers;

/// <summary>
/// Self-service profile endpoints. Every route here acts on the caller carried by the
/// access token and takes no id — there is nothing to escalate to. Administering other
/// users (list, create, roles, deactivate) is a separate API that does not exist yet;
/// the admin pages say so rather than pretending.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController(ISender mediator) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var profile = await mediator.Send(new GetProfileQuery());
        return Ok(new { success = true, data = profile });
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command)
    {
        var profile = await mediator.Send(command);
        return Ok(new { success = true, data = profile });
    }
}
