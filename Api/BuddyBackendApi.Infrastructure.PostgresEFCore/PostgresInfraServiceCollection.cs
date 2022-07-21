using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore;

public static class PostgresInfraServiceCollection
{
    public static IServiceCollection AddPostgresInfra(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<EfContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IOrganizationRepository, EfOrganizationRepository>();
        services.AddScoped<IMatchStatRepository, EfMatchStatRepository>();

        return services;
    }
}
