using Rpi.Data.Repositories;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Services.Implementations;

public class GoalStatusService(IGoalStatusRepository statuses) : IGoalStatusService
{
    public async Task<IReadOnlyList<GoalStatusResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await statuses.GetAllAsync(cancellationToken);
        return result.Select(GoalStatusResponse.From).ToList();
    }
}
