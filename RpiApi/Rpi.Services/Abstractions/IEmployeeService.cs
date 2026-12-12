using Rpi.Services.Contracts;

namespace Rpi.Services.Abstractions;

public interface IEmployeeService
{
    Task<EmployeeResponse?> GetEmployeeAsync(int employeeUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmployeeResponse>> GetReportsForAsync(int managerUserId, CancellationToken cancellationToken = default);
}
