using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.InfrastructureMongoDB.Repositories;

public class OrganizationRepositoryMongoDb : IOrganizationRepository
{
    private readonly MongoContext _context;

    public OrganizationRepositoryMongoDb(MongoContext context)
    {
        _context = context;
    }

    public Organization CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes, GeoPosition location)
    {
        var organization = new Organization(name, email, providedPurposes, location);

        _context.OrganizationCollection.InsertOne(organization);
        return organization;
    }

    public void UpdateOrganization(Organization changedOrganization)
    {
        throw new NotImplementedException();
    }

    public void DeleteOrganization(Organization organization)
    {
        throw new NotImplementedException();
    }
}
