using RpiApp.Models;

namespace RpiApp.Services;

public interface IRpiApiClient
{
	/// <summary>Users offered by the simulated login (development only).</summary>
	Task<IReadOnlyList<LoginUser>> GetLoginUsersAsync(CancellationToken cancellationToken = default);

	Task<IReadOnlyList<GoalItem>> GetMyGoalsAsync(CancellationToken cancellationToken = default);

	Task<GoalItem> CreateGoalAsync(CreateGoalInput input, CancellationToken cancellationToken = default);

	Task<GoalItem> UpdateGoalAsync(long goalId, UpdateGoalInput input, CancellationToken cancellationToken = default);

	Task DeleteGoalAsync(long goalId, CancellationToken cancellationToken = default);

	Task<IReadOnlyList<FiscalYearItem>> GetFiscalYearsAsync(CancellationToken cancellationToken = default);
}
