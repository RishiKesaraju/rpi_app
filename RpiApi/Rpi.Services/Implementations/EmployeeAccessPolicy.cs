using Rpi.Data.Repositories;
using Rpi.Services.Abstractions;
using Rpi.Services.Exceptions;

namespace Rpi.Services.Implementations;

public class EmployeeAccessPolicy(ICurrentUser currentUser, IUserRepository users) : IEmployeeAccessPolicy
{
    public async Task EnsureCanAccessAsync(int employeeUserId, CancellationToken cancellationToken = default)
    {
        if (employeeUserId == currentUser.UserId) return;

        if (!await IsDescendantAsync(employeeUserId, cancellationToken))
        {
            throw new ForbiddenException("You do not have access to this employee's data.");
        }
    }

    public async Task EnsureCanManageAsync(int employeeUserId, CancellationToken cancellationToken = default)
    {
        if (employeeUserId == currentUser.UserId)
        {
            throw new ForbiddenException("You cannot manage yourself through the employee management policy.");
        }

        if (!await IsDescendantAsync(employeeUserId, cancellationToken))
        {
            throw new ForbiddenException("You do not have permission to manage this employee.");
        }
    }

    private async Task<bool> IsDescendantAsync(int employeeUserId, CancellationToken cancellationToken)
    {
        var allActive = await users.GetAllActiveAsync(cancellationToken);
        var byId = allActive.ToDictionary(u => u.UserId);

        var visited = new HashSet<int>();
        var cursor = employeeUserId;

        while (visited.Add(cursor) && byId.TryGetValue(cursor, out var employee))
        {
            if (employee.ManagerUserId == currentUser.UserId)
                return true;

            if (!employee.ManagerUserId.HasValue)
                return false;

            cursor = employee.ManagerUserId.Value;
        }

        return false;
    }
}