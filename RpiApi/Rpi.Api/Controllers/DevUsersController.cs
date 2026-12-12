using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

/// <summary>Development-only helper for the simulated login. Remove once real authentication exists.</summary>
[ApiController]
[Route("api/dev/users")]
public class DevUsersController(IUserDirectoryService directory, IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoginUserResponse>>> GetUsers(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
            return NotFound();

        return Ok(await directory.GetLoginUsersAsync(cancellationToken));
    }
}
