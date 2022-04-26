using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.InfrastructureMongoDB.Repositories;

public class OrganizationRepositoryMongoDB : IOrganizationRepository
{
    public Organization CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes, GeoPosition location)
    {
        throw new NotImplementedException();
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
