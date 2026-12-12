using Rpi.Services.Contracts;

namespace Rpi.Services.Abstractions;

public interface IGoalStatusService
{
    Task<IReadOnlyList<GoalStatusResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
