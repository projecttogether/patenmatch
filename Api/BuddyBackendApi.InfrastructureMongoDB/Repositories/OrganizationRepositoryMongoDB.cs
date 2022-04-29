using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using MongoDB.Driver;

namespace BuddyBackendApi.InfrastructureMongoDB.Repositories;

public class OrganizationRepositoryMongoDb : IOrganizationRepository
{
    private readonly MongoContext _context;

    public OrganizationRepositoryMongoDb(MongoContext context)
    {
        _context = context;
    }

    public Organization CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, int capacity)
    {
        var organization = new Organization(name, email, providedPurposes, location, capacity);

        _context.OrganizationCollection.InsertOne(organization);
        return organization;
    }

    public IEnumerable<Organization> FindAll()
    {
        return _context.OrganizationCollection.Find(_ => true).ToList();
    }

    public void UpdateOrganization(Organization changedOrganization)
    {
        throw new NotImplementedException();
    }

    public void DeleteOrganization(string id)
    {
        _context.OrganizationCollection.DeleteOne(o => o.Id == id);
    }
}
