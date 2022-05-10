using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using MongoDB.Driver;

namespace BuddyBackendApi.Infrastructure.MongoDB.Repositories;

public class OrganizationRepositoryMongoDb : IOrganizationRepository
{
    private readonly MongoContext _context;

    public OrganizationRepositoryMongoDb(MongoContext context)
    {
        _context = context;
    }

    public async Task<Organization> CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, string address, double maxDistanceKm, int capacity)
    {
        var organization = new Organization(name, email, providedPurposes, location, address, maxDistanceKm, capacity);

        await _context.OrganizationCollection.InsertOneAsync(organization);
        return organization;
    }

    public async Task<IEnumerable<Organization>> FindAll()
    {
        return (await _context.OrganizationCollection.FindAsync(_ => true)).ToEnumerable();
    }

    public async Task<IEnumerable<Organization>> FindByMandatoryCriteria(GeoPosition userLocation, Purpose purpose)
    {
        return (await FindAll())
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm)
            .Where(org => org.ProvidedPurposes.Contains(purpose));
    }

    public async Task<Organization?> FindById(string id)
    {
        return (await _context.OrganizationCollection.FindAsync(o => o.Id == id)).FirstOrDefault();
    }

    public async Task<Organization> UpdateOrganization(string id, string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, string address, double maxDistanceKm, int capacity)
    {
        var organization = await FindById(id);
        if (organization == null)
            throw new OrganizationNotFoundException();

        organization.UpdatedAt = DateTime.UtcNow;
        organization.Name = name;
        organization.Email = email;
        organization.ProvidedPurposes = providedPurposes;
        organization.Location = location;
        organization.Address = address;
        organization.MaxDistanceKm = maxDistanceKm;
        organization.Capacity = capacity;

        await _context.OrganizationCollection.ReplaceOneAsync(o => o.Id == id, organization);
        return organization;
    }

    public async Task DeleteOrganization(string id)
    {
        await _context.OrganizationCollection.DeleteOneAsync(o => o.Id == id);
    }
}
