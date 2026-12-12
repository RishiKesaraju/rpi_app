using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rpi.Data.Repositories;

namespace Rpi.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RpiDb")
            ?? throw new InvalidOperationException("Connection string 'RpiDb' not found.");

        services.AddDbContext<RpiDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserCredentialRepository, UserCredentialRepository>();
        services.AddScoped<IGoalRepository, GoalRepository>();
        services.AddScoped<IGoalStatusRepository, GoalStatusRepository>();
        services.AddScoped<IGoalUpdateRepository, GoalUpdateRepository>();
        services.AddScoped<IFiscalYearRepository, FiscalYearRepository>();

        return services;
    }
}
