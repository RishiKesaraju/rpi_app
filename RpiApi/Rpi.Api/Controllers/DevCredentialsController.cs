using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

/// <summary>Development-only helper to set a user's password by hand. Remove once there is a manage-employees page.</summary>
[ApiController]
[Route("api/dev/credentials")]
public class DevCredentialsController(IAuthService authService, IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SetPassword(SetPasswordRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
            return NotFound();

        await authService.SetPasswordAsync(request.UserId, request.Password, cancellationToken);
        return NoContent();
    }
}
