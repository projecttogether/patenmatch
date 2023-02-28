using BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories;
using BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories.Locals;
using BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories.Mentees;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Patenmatch.Domain.Repositories;
using Patenmatch.Domain.Repositories.Locals;
using Patenmatch.Domain.Repositories.Mentees;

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
