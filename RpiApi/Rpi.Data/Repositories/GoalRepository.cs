using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public class GoalRepository(RpiDbContext context) : IGoalRepository
{
    public Task<Goal?> GetByIdAsync(long goalId, CancellationToken cancellationToken = default) =>
        context.Goals
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.GoalId == goalId && g.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Goal>> GetByEmployeeAsync(int employeeUserId, int? fiscalYearId, CancellationToken cancellationToken = default) =>
        await context.Goals
            .AsNoTracking()
            .Where(g => g.EmployeeUserId == employeeUserId && g.IsActive)
            .Where(g => fiscalYearId == null || g.FiscalYearId == fiscalYearId)
            .OrderBy(g => g.DisplayOrder)
            .ThenBy(g => g.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Goal goal, CancellationToken cancellationToken = default)
    {
        context.Goals.Add(goal);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Goal goal, CancellationToken cancellationToken = default)
    {
        context.Goals.Update(goal);
        await context.SaveChangesAsync(cancellationToken);
    }
}
