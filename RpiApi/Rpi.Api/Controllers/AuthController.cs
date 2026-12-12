using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginUserResponse>> Login(LoginRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.LoginAsync(request, cancellationToken));
}
