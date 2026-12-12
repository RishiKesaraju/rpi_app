using Microsoft.AspNetCore.Mvc;
using RpiTracker.Api.Models;
using RpiTracker.Api.Services;

namespace RpiTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoalsController : ControllerBase
{
    private readonly IGoalService _goalService;

    public GoalsController(IGoalService goalService)
    {
        _goalService = goalService;
    }

    /// <summary>All goals belonging to one employee (GET).</summary>
    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetForEmployee(int employeeId)
    {
        var goals = await _goalService.GetGoalsForEmployeeAsync(employeeId);
        return Ok(goals);
    }

    /// <summary>One goal's full detail, including metric tiers and updates (GET).</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var goal = await _goalService.GetGoalByIdAsync(id);
        if (goal is null) return NotFound();
        return Ok(goal);
    }

    /// <summary>Create a new goal (POST).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(Goal goal)
    {
        var created = await _goalService.CreateGoalAsync(goal);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update a goal's editable fields (PUT).</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Goal goal)
    {
        goal.Id = id;
        await _goalService.UpdateGoalAsync(goal);
        return NoContent();
    }

    /// <summary>Change just a goal's Green/Yellow/Red status (PUT).</summary>
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] GoalStatus status)
    {
        await _goalService.UpdateGoalStatusAsync(id, status);
        return NoContent();
    }

    /// <summary>Delete a goal permanently (DELETE).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _goalService.DeleteGoalAsync(id);
        return NoContent();
    }

    /// <summary>Add a Result/Progress/Issue/Action log entry to a goal (POST).</summary>
    [HttpPost("{id:int}/entries")]
    public async Task<IActionResult> AddEntry(int id, UpdateEntry entry)
    {
        entry.GoalId = id;
        var saved = await _goalService.AddUpdateEntryAsync(entry);
        return Ok(saved);
    }

    /// <summary>Count of goals by status for one employee (GET).</summary>
    [HttpGet("employee/{employeeId:int}/status-summary")]
    public async Task<IActionResult> GetStatusSummary(int employeeId)
    {
        var summary = await _goalService.GetStatusSummaryAsync(employeeId);
        return Ok(summary);
    }
}
