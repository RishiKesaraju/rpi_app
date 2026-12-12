using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public interface IGoalStatusRepository
{
    Task<GoalStatus?> GetByIdAsync(byte goalStatusId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GoalStatus>> GetAllAsync(CancellationToken cancellationToken = default);
}
