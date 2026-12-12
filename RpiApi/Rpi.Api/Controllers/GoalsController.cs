using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoalsController(IGoalService goalService) : ControllerBase
{
    /// <summary>Goals of the current user, or of a direct report when <paramref name="employeeUserId"/> is given.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GoalResponse>>> GetGoals(
        [FromQuery] int? employeeUserId, [FromQuery] int? fiscalYearId, CancellationToken cancellationToken) =>
        Ok(await goalService.GetGoalsAsync(employeeUserId, fiscalYearId, cancellationToken));

    [HttpGet("{goalId:long}")]
    public async Task<ActionResult<GoalResponse>> GetGoal(long goalId, CancellationToken cancellationToken) =>
        Ok(await goalService.GetGoalAsync(goalId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<GoalResponse>> CreateGoal(CreateGoalRequest request, CancellationToken cancellationToken)
    {
        var goal = await goalService.CreateGoalAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetGoal), new { goalId = goal.GoalId }, goal);
    }

    [HttpPut("{goalId:long}")]
    public async Task<ActionResult<GoalResponse>> UpdateGoal(long goalId, UpdateGoalRequest request, CancellationToken cancellationToken) =>
        Ok(await goalService.UpdateGoalAsync(goalId, request, cancellationToken));

    /// <summary>The update history of a goal, newest first.</summary>
    [HttpGet("{goalId:long}/updates")]
    public async Task<ActionResult<IReadOnlyList<GoalUpdateResponse>>> GetUpdates(long goalId, CancellationToken cancellationToken) =>
        Ok(await goalService.GetUpdatesAsync(goalId, cancellationToken));

    /// <summary>Records a progress update (status, percent complete, progress, issues, next steps).</summary>
    [HttpPost("{goalId:long}/updates")]
    public async Task<ActionResult<GoalResponse>> AddUpdate(long goalId, AddGoalUpdateRequest request, CancellationToken cancellationToken) =>
        Ok(await goalService.AddUpdateAsync(goalId, request, cancellationToken));

    /// <summary>Quick status change without the full update form.</summary>
    [HttpPut("{goalId:long}/status")]
    public async Task<ActionResult<GoalResponse>> SetStatus(long goalId, SetGoalStatusRequest request, CancellationToken cancellationToken) =>
        Ok(await goalService.SetStatusAsync(goalId, request, cancellationToken));

    [HttpDelete("{goalId:long}")]
    public async Task<IActionResult> DeleteGoal(long goalId, CancellationToken cancellationToken)
    {
        await goalService.DeleteGoalAsync(goalId, cancellationToken);
        return NoContent();
    }
}
