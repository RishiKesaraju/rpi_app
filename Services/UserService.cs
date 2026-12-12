using Microsoft.EntityFrameworkCore;
using RpiTracker.Api.Data;
using RpiTracker.Api.Models;

namespace RpiTracker.Api.Services;

public interface IUserService
{
    Task<List<AppUser>> GetAllUsersAsync();
    Task<AppUser?> GetUserByIdAsync(int id);
    Task<List<AppUser>> GetDirectReportsAsync(int managerId);
}

public class UserService : IUserService
{
    private readonly RpiDbContext _db;

    public UserService(RpiDbContext db)
    {
        _db = db;
    }

    public async Task<List<AppUser>> GetAllUsersAsync() =>
        await _db.Users.Include(u => u.DirectReports).OrderBy(u => u.FullName).ToListAsync();

    public async Task<AppUser?> GetUserByIdAsync(int id) =>
        await _db.Users.Include(u => u.DirectReports).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<List<AppUser>> GetDirectReportsAsync(int managerId) =>
        await _db.Users.Where(u => u.ManagerId == managerId).OrderBy(u => u.FullName).ToListAsync();
}
