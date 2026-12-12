using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public interface IGoalUpdateRepository
{
    /// <summary>The most recent update of a goal, with its status loaded, or null when there is none.</summary>
    Task<GoalUpdate?> GetLatestAsync(long goalId, CancellationToken cancellationToken = default);

    /// <summary>The most recent update of each given goal (goals without updates are absent).</summary>
    Task<IReadOnlyDictionary<long, GoalUpdate>> GetLatestByGoalIdsAsync(
        IReadOnlyCollection<long> goalIds, CancellationToken cancellationToken = default);

    /// <summary>Every update of a goal, newest first, with the status and the person who made it loaded.</summary>
    Task<IReadOnlyList<GoalUpdate>> GetByGoalAsync(long goalId, CancellationToken cancellationToken = default);

    Task AddAsync(GoalUpdate update, CancellationToken cancellationToken = default);
}
