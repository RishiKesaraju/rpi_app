using Rpi.Entities.Models;

namespace Rpi.Services.Contracts;

public sealed record EmployeeResponse(
    int UserId, string? EmployeeNumber, string FullName, string Email,
    string? JobTitle, string? Department, bool IsManager)
{
    public static EmployeeResponse From(User user, bool isManager) => new(
        user.UserId, user.EmployeeNumber, $"{user.FirstName} {user.LastName}",
        user.Email, user.JobTitle, user.Department, isManager);
}
