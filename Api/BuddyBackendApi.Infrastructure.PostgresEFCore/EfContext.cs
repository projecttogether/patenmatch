using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainModel.Mentees;
using Microsoft.EntityFrameworkCore;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore;

public class EfContext : DbContext
{
    public DbSet<Organization> Organizations { get; init; } = null!;

    public DbSet<MatchStat> MatchStats { get; init; } = null!;

    public DbSet<ContactOrganizationStat> LocalsContactOrganizationStats { get; init; } = null!;

    public EfContext(DbContextOptions<EfContext> options) : base(options)
    {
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

        builder.Entity<ContactOrganizationStat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Location).HasConversion(
                l => new NpgsqlTypes.NpgsqlPoint(l.Latitude, l.Longitude),
                l => new GeoPosition(l.X, l.Y));
            entity.Property(e => e.TargetGroups).HasColumnType("json");
        });
    }
}
