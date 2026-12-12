using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController(IEmployeeService employeeService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("{employeeUserId:int}")]
    public async Task<ActionResult<EmployeeResponse>> GetEmployee(int employeeUserId, CancellationToken cancellationToken)
    {
        var employee = await employeeService.GetEmployeeAsync(employeeUserId, cancellationToken);
        return employee is null ? NotFound() : Ok(employee);
    }

    /// <summary>Direct reports of the requested manager. The requested manager must be self or a descendant.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeResponse>>> GetEmployees([FromQuery] int? managerUserId, CancellationToken cancellationToken) =>
        Ok(await employeeService.GetReportsForAsync(managerUserId ?? currentUser.UserId, cancellationToken));
}
