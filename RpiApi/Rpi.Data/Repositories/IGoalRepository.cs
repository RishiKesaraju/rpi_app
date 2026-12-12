using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public interface IGoalRepository
{
    Task<Goal?> GetByIdAsync(long goalId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Goal>> GetByEmployeeAsync(int employeeUserId, int? fiscalYearId, CancellationToken cancellationToken = default);

    Task AddAsync(Goal goal, CancellationToken cancellationToken = default);

    Task UpdateAsync(Goal goal, CancellationToken cancellationToken = default);
}
