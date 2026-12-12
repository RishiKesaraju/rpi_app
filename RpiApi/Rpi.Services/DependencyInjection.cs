using Microsoft.Extensions.DependencyInjection;
using Rpi.Services.Abstractions;
using Rpi.Services.Implementations;

namespace Rpi.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeAccessPolicy, EmployeeAccessPolicy>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IGoalService, GoalService>();
        services.AddScoped<IGoalStatusService, GoalStatusService>();
        services.AddScoped<IFiscalYearService, FiscalYearService>();
        services.AddScoped<IUserDirectoryService, UserDirectoryService>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
