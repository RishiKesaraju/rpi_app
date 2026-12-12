using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public class GoalUpdateRepository(RpiDbContext context) : IGoalUpdateRepository
{
    public Task<GoalUpdate?> GetLatestAsync(long goalId, CancellationToken cancellationToken = default) =>
        context.GoalUpdates
            .AsNoTracking()
            .Include(u => u.GoalStatus)
            .Where(u => u.GoalId == goalId)
            .OrderByDescending(u => u.CreatedAt)
            .ThenByDescending(u => u.GoalUpdateId)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<long, GoalUpdate>> GetLatestByGoalIdsAsync(
        IReadOnlyCollection<long> goalIds, CancellationToken cancellationToken = default)
    {
        if (goalIds.Count == 0)
            return new Dictionary<long, GoalUpdate>();

        var ids = goalIds.ToArray();
        var updates = await context.GoalUpdates
            .AsNoTracking()
            .Include(u => u.GoalStatus)
            .Where(u => ids.Contains(u.GoalId))
            .ToListAsync(cancellationToken);

        return updates
            .GroupBy(u => u.GoalId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.GoalUpdateId).First());
    }

    public async Task<IReadOnlyList<GoalUpdate>> GetByGoalAsync(long goalId, CancellationToken cancellationToken = default) =>
        await context.GoalUpdates
            .AsNoTracking()
            .Include(u => u.GoalStatus)
            .Include(u => u.UpdatedByUser)
            .Where(u => u.GoalId == goalId)
            .OrderByDescending(u => u.CreatedAt)
            .ThenByDescending(u => u.GoalUpdateId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(GoalUpdate update, CancellationToken cancellationToken = default)
    {
        context.GoalUpdates.Add(update);
        await context.SaveChangesAsync(cancellationToken);
    }
}
