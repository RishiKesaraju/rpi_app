using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public class UserRepository(RpiDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive, cancellationToken);

    public async Task<IReadOnlyList<User>> GetAllActiveAsync(CancellationToken cancellationToken = default) =>
        await context.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetDirectReportsAsync(int managerUserId, CancellationToken cancellationToken = default) =>
        await context.Users
            .AsNoTracking()
            .Where(u => u.ManagerUserId == managerUserId && u.IsActive)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync(cancellationToken);

    public Task<bool> IsDirectReportAsync(int managerUserId, int employeeUserId, CancellationToken cancellationToken = default) =>
        context.Users.AnyAsync(
            u => u.UserId == employeeUserId && u.ManagerUserId == managerUserId && u.IsActive,
            cancellationToken);
}
