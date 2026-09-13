using Microsoft.AspNetCore.Mvc;
using RpiTracker.Api.Services;

namespace RpiTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>List every user (GET).</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>Get one user by id (GET).</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user is null) return NotFound();
        return Ok(user);
    }

    /// <summary>List a manager's direct reports (GET).</summary>
    [HttpGet("{id:int}/direct-reports")]
    public async Task<IActionResult> GetDirectReports(int id)
    {
        var reports = await _userService.GetDirectReportsAsync(id);
        return Ok(reports);
    }
}
