using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.Infrastructure.PostgresEFCore;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories;

public class EfOrganizationRepository : IOrganizationRepository
{
    private readonly EfContext _context;

    public EfOrganizationRepository(EfContext context)
    {
        _context = context;
    }

    public Task Create(Organization organization)
    {
        _context.Organizations.Add(organization);
        return _context.SaveChangesAsync();
    }

    public Task Update(Organization organization)
    {
        _context.Organizations.Attach(organization);
        return _context.SaveChangesAsync();
    }

    public Task<IEnumerable<Organization>> FindAll()
    {
        return Task.FromResult(_context.Organizations.AsEnumerable());
    }

    public Task<IEnumerable<Organization>> FindByMandatoryCriteria(bool enabled, GeoPosition userLocation, TargetGroup targetGroup)
    {
        return Task.FromResult(_context.Organizations
            .Where(org => org.Enabled == enabled)
            .ToList()
            .Where(org => org.TargetGroups.Contains(targetGroup))
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm));
    }

    public Task<Organization?> FindById(Guid id)
    {
        return _context.Organizations.FindAsync(id).AsTask();
    }

    public async Task DeleteOrganization(Guid id)
    {
        var organization = await FindById(id);
        if (organization != null)
        {
            _context.Organizations.Remove(organization);
            await _context.SaveChangesAsync();
        }
    }
}
