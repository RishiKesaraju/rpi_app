using Rpi.Data.Repositories;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Services.Implementations;

public class UserDirectoryService(IUserRepository users) : IUserDirectoryService
{
    public async Task<IReadOnlyList<LoginUserResponse>> GetLoginUsersAsync(CancellationToken cancellationToken = default)
    {
        var all = await users.GetAllActiveAsync(cancellationToken);
        var managerIds = all.Where(u => u.ManagerUserId.HasValue).Select(u => u.ManagerUserId!.Value).ToHashSet();

        return all
            .Select(u => new LoginUserResponse(u.UserId, $"{u.FirstName} {u.LastName}", u.JobTitle, managerIds.Contains(u.UserId)))
            .ToList();
    }
}
