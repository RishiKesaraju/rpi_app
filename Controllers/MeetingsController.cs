using Microsoft.AspNetCore.Mvc;
using RpiTracker.Api.Models;
using RpiTracker.Api.Services;

namespace RpiTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeetingsController : ControllerBase
{
    private readonly IMeetingService _meetingService;

    public MeetingsController(IMeetingService meetingService)
    {
        _meetingService = meetingService;
    }

    /// <summary>1:1 meetings between a manager and employee (GET).</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int managerId, [FromQuery] int employeeId)
    {
        var meetings = await _meetingService.GetMeetingsAsync(managerId, employeeId);
        return Ok(meetings);
    }

    /// <summary>Start a new 1:1 meeting (POST).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(OneOnOneMeeting meeting)
    {
        var created = await _meetingService.CreateMeetingAsync(meeting);
        return Ok(created);
    }

    /// <summary>Mark a meeting as completed (PUT).</summary>
    [HttpPut("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        await _meetingService.CompleteMeetingAsync(id);
        return NoContent();
    }
}
