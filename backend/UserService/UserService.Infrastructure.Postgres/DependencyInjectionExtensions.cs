using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Core.Repositories;
using UserService.Infrastructure.Postgres.Repositories;

namespace UserService.Infrastructure.Postgres;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddInfrastructurePostgres(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<UserServiceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Database")));

        services.AddScoped<IUserReadDbContext>(sp => sp.GetRequiredService<UserServiceDbContext>());
        services.AddScoped<ITreeRepository, TreeRepository>();
        services.AddScoped<IJournalRepository, JournalRepository>();

        return services;
    }
}