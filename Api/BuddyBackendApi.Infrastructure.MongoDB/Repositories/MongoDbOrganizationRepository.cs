using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using MongoDB.Driver;

namespace BuddyBackendApi.Infrastructure.MongoDB.Repositories;

public class MongoDbOrganizationRepository : IOrganizationRepository
{
    private readonly MongoContext _context;

    public MongoDbOrganizationRepository(MongoContext context)
    {
        _context = context;
    }

    public async Task Create(Organization organization)
    {
        await _context.OrganizationCollection.InsertOneAsync(organization);
    }

    public async Task Update(Organization organization)
    {
        await _context.OrganizationCollection.ReplaceOneAsync(org => org.Id == organization.Id,
            organization);
    }

    public async Task<IEnumerable<Organization>> FindAll()
    {
        return (await _context.OrganizationCollection.FindAsync(_ => true)).ToEnumerable();
    }

    public async Task<IEnumerable<Organization>> FindByMandatoryCriteria(bool enabled, GeoPosition userLocation, TargetGroup targetGroup)
    {
        return (await FindAll())
            .Where(org => org.Enabled == enabled)
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm)
            .Where(org => org.TargetGroups.Contains(targetGroup));
    }

    public async Task<Organization?> FindById(Guid id)
    {
        return (await _context.OrganizationCollection.FindAsync(o => o.Id == id)).FirstOrDefault();
    }

    public async Task DeleteOrganization(Guid id)
    {
        await _context.OrganizationCollection.DeleteOneAsync(o => o.Id == id);
    }
}
