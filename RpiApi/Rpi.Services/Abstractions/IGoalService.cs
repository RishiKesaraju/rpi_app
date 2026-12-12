using Rpi.Services.Contracts;

namespace Rpi.Services.Abstractions;

public interface IGoalService
{
    Task<IReadOnlyList<GoalResponse>> GetGoalsAsync(int? employeeUserId, int? fiscalYearId, CancellationToken cancellationToken = default);

    Task<GoalResponse> GetGoalAsync(long goalId, CancellationToken cancellationToken = default);

    Task<GoalResponse> CreateGoalAsync(CreateGoalRequest request, CancellationToken cancellationToken = default);

    Task<GoalResponse> UpdateGoalAsync(long goalId, UpdateGoalRequest request, CancellationToken cancellationToken = default);

    /// <summary>The update history of a goal, newest first.</summary>
    Task<IReadOnlyList<GoalUpdateResponse>> GetUpdatesAsync(long goalId, CancellationToken cancellationToken = default);

    /// <summary>Records a progress update (status, percent complete, notes) on a goal.</summary>
    Task<GoalResponse> AddUpdateAsync(long goalId, AddGoalUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Quick status change: records a new update with the new status and the previous percent and notes.</summary>
    Task<GoalResponse> SetStatusAsync(long goalId, SetGoalStatusRequest request, CancellationToken cancellationToken = default);

    /// <summary>Soft delete: the goal is deactivated, not removed.</summary>
    Task DeleteGoalAsync(long goalId, CancellationToken cancellationToken = default);
}
