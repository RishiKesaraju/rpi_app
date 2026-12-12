using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public class GoalStatusRepository(RpiDbContext context) : IGoalStatusRepository
{
    public Task<GoalStatus?> GetByIdAsync(byte goalStatusId, CancellationToken cancellationToken = default) =>
        context.GoalStatuses
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.GoalStatusId == goalStatusId, cancellationToken);

    public async Task<IReadOnlyList<GoalStatus>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.GoalStatuses
            .AsNoTracking()
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.GoalStatusId)
            .ToListAsync(cancellationToken);
}
