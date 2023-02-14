using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Repositories.Locals;
using BuddyBackendApi.DomainServices.Repositories.Mentees;
using BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories;
using BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories.Locals;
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
        services.AddScoped<IContactOrganizationStatRepository, EfContactOrganizationStatRepository>();

        return services;
    }
}
