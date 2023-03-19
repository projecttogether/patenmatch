using Patenmatch.Domain;
using Patenmatch.Domain.Model;
using Patenmatch.Domain.Repositories;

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

    public Task<IEnumerable<Organization>> FindByMandatoryCriteria(bool? enabledNewcomer, bool? enabledLocals,
        GeoPosition userLocation, IEnumerable<TargetGroup> targetGroups)
    {
        var query = _context.Organizations.AsQueryable();
        if (enabledNewcomer.HasValue)
            query = query.Where(org => org.EnabledNewcomer == enabledNewcomer);
        if (enabledLocals.HasValue)
            query = query.Where(org => org.EnabledLocals == enabledLocals);

        // TODO: Add pre-filtering based on database methods to make the result set smaller
        // TODO: e.g. consider the a heuristics on the location

        var targetGroupsEmpty = !targetGroups.Any();

        return Task.FromResult(query
            .ToList()
            .Where(org => org.TargetGroups.Any(targetGroups.Contains) || targetGroupsEmpty)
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
