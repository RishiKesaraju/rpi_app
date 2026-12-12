using Rpi.Data.Repositories;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Services.Implementations;

public class EmployeeService(
    IEmployeeAccessPolicy accessPolicy,
    IUserRepository users) : IEmployeeService
{
    public async Task<EmployeeResponse?> GetEmployeeAsync(
        int employeeUserId,
        CancellationToken cancellationToken = default)
    {
        await accessPolicy.EnsureCanAccessAsync(employeeUserId, cancellationToken);

        var user = await users.GetByIdAsync(employeeUserId, cancellationToken);

        if (user is null)
            return null;

        var allActive = await users.GetAllActiveAsync(cancellationToken);

        var isManager = allActive.Any(
            employee => employee.ManagerUserId == user.UserId);

        return EmployeeResponse.From(user, isManager);
    }

    public async Task<IReadOnlyList<EmployeeResponse>> GetReportsForAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
    {
        await accessPolicy.EnsureCanAccessAsync(managerUserId, cancellationToken);

        var reports = await users.GetDirectReportsAsync(
            managerUserId,
            cancellationToken);

        var allActive = await users.GetAllActiveAsync(cancellationToken);

        var managerIds = allActive
            .Where(employee => employee.ManagerUserId.HasValue)
            .Select(employee => employee.ManagerUserId!.Value)
            .ToHashSet();

        return reports
            .Select(employee => EmployeeResponse.From(
                employee,
                managerIds.Contains(employee.UserId)))
            .ToList();
    }
}