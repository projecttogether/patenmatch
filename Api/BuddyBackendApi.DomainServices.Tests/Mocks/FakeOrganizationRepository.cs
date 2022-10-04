using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.DomainServices.Tests.Mocks;

/// <summary>
/// Fake implementation of an organization repository that doesn't use the database
/// </summary>
public class FakeOrganizationRepository : IOrganizationRepository
{
    private ICollection<Organization> _organizations = new List<Organization>();

#region IOrganizationRepo implementation
    public Task<Organization> CreateOrganization(bool enabled, string name, string email,
        ICollection<TargetGroup> targetGroups, GeoPosition location, string address, double maxDistanceKm, int capacity)
    {
        var organization = new Organization(enabled, name, email, targetGroups, location, address, maxDistanceKm, capacity);
        _organizations.Add(organization);
        return Task.FromResult(organization);
    }

    public Task Create(Organization organization)
    {
        _organizations.Add(organization);
        return Task.CompletedTask;
    }

    public Task Update(Organization organization)
    {
        _organizations = _organizations.Select(org => organization.Id == org.Id ? organization : org)
            .ToList();
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Organization>> FindAll()
    {
        return Task.FromResult<IEnumerable<Organization>>(_organizations);
    }

    public Task<IEnumerable<Organization>> FindByMandatoryCriteria(bool enabled, GeoPosition userLocation,
        TargetGroup targetGroup)
    {
        return Task.FromResult(_organizations
            .Where(org => org.Enabled == enabled)
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm)
            .Where(org => org.TargetGroups.Contains(targetGroup)));
    }

    public Task<Organization?> FindById(Guid id)
    {
        return Task.FromResult(_organizations.FirstOrDefault(org => org.Id == id));
    }

    public async Task DeleteOrganization(Guid id)
    {
        var organization = await FindById(id);
        if (organization != null)
        {
            _organizations.Remove(organization);
        }
    }
#endregion

#region Additional fake methods

    public void Clear()
    {
        _organizations.Clear();
    }

    public Organization First => _organizations.First();

    #endregion
}
