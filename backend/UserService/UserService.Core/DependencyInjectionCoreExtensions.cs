using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Core.Features.Auth;
using UserService.Core.Features.Journal;
using UserService.Core.Features.Tree;

namespace UserService.Core;

public static class DependencyInjectionCoreExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuthenticateHandler>();
        services.AddScoped<CreateNodeHandler>();
        services.AddScoped<GetTreeHandler>();
        services.AddScoped<DeleteNodeHandler>();
        services.AddScoped<RenameNodeHandler>();
        services.AddScoped<GetJournalRecordHandler>();
        services.AddScoped<GetJournalRecordsRangeHandler>();

        return services;
    }
}