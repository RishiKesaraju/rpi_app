using Microsoft.AspNetCore.Mvc;
using RpiTracker.Api.Services;

namespace RpiTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    public record LoginRequest(string Email, string Password);
    public record RegisterRequest(string FullName, string Title, string Email, string Password, int? ManagerId);

    /// <summary>Log in with email + password. Returns the user record on success.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _authService.LoginAsync(request.Email, request.Password);
        if (user is null) return Unauthorized(new { message = "Email or password is incorrect." });
        return Ok(user);
    }

    /// <summary>Create a new account.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            var user = await _authService.RegisterAsync(request.FullName, request.Title, request.Email, request.Password, request.ManagerId);
            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
