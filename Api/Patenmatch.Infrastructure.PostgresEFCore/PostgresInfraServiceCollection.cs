using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Patenmatch.Domain.Repositories;
using Patenmatch.Domain.Repositories.Locals;
using Patenmatch.Domain.Repositories.Mentees;
using Patenmatch.Infrastructure.PostgresEFCore.Repositories;
using Patenmatch.Infrastructure.PostgresEFCore.Repositories.Locals;
using Patenmatch.Infrastructure.PostgresEFCore.Repositories.Mentees;

namespace Patenmatch.Infrastructure.PostgresEFCore;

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
