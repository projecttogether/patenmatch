using System.Security.Cryptography.X509Certificates;
using BuddyBackendApi.DomainModel;
using Microsoft.EntityFrameworkCore;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore;

public class EfContext : DbContext
{
    public DbSet<Organization> Organizations { get; init; } = null!;

    public DbSet<MatchStat> MatchStats { get; init; } = null!;

    public EfContext(DbContextOptions<EfContext> options) : base(options)
    {
        var localTrustStore = new X509Store(StoreName.Root);
        var certCollection = new X509Certificate2Collection();
        certCollection.Import("global-bundle.p7b");

        try
        {
            localTrustStore.Open(OpenFlags.ReadWrite);
            localTrustStore.AddRange(certCollection);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Root certificate import failed: " + ex.Message);
            throw;
        }
        finally
        {
            localTrustStore.Close();
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Location).HasConversion(
                l => new NpgsqlTypes.NpgsqlPoint(l.Latitude, l.Longitude),
                l => new GeoPosition(l.X, l.Y));
            entity.Property(e => e.TargetGroups).HasColumnType("jsonb");
        });

        builder.Entity<MatchStat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Location).HasConversion(
                l => new NpgsqlTypes.NpgsqlPoint(l.Latitude, l.Longitude),
                l => new GeoPosition(l.X, l.Y));
        });
    }
}
