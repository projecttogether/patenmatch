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

    public Organization? FindById(string id)
    {
        return _context.OrganizationCollection.Find(o => o.Id == id).FirstOrDefault();
    }

    public Organization UpdateOrganization(string id, string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, int capacity)
    {
        var organization = new Organization(name, email, providedPurposes, location, capacity)
        {
            Id = id
        };
        _context.OrganizationCollection.ReplaceOne(o => o.Id == id, organization);
        return organization;
    }

    public void DeleteOrganization(string id)
    {
        _context.OrganizationCollection.DeleteOne(o => o.Id == id);
    }
}
