namespace Rpi.Services.Abstractions;

/// <summary>Decides whose data the current user may see or act on.</summary>
public interface IEmployeeAccessPolicy
{
    /// <summary>Allows the current user or any employee beneath them in the reporting hierarchy.</summary>
    Task EnsureCanAccessAsync(int employeeUserId, CancellationToken cancellationToken = default);

    /// <summary>Allows self or direct reports for goal-changing operations.</summary>
    Task EnsureCanManageAsync(int employeeUserId, CancellationToken cancellationToken = default);
}
