using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore;

/**
 * This class is used only at design-time for creating the migrations via `dotnet-ef migrations add <name>`.
 * The credentials for the application itself are located in appsettings*.json
 */
public class EfContextFactory : IDesignTimeDbContextFactory<EfContext>
{
    public EfContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EfContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Database=patenmatch;Username=patenmatch;Password=patenmatch");

        return new EfContext(optionsBuilder.Options);
    }
}
