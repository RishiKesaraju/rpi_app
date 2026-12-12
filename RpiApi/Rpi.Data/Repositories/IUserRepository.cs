using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<User>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<User>> GetDirectReportsAsync(int managerUserId, CancellationToken cancellationToken = default);

    Task<bool> IsDirectReportAsync(int managerUserId, int employeeUserId, CancellationToken cancellationToken = default);
}
