using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

[ApiController]
[Route("api/goal-statuses")]
public class GoalStatusesController(IGoalStatusService goalStatusService) : ControllerBase
{
    /// <summary>The statuses a goal update can use (for the status dropdown).</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GoalStatusResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await goalStatusService.GetAllAsync(cancellationToken));
}
