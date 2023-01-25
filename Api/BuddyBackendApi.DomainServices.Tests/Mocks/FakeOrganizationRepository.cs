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
    public Task<Organization> CreateOrganization(bool enabledNewcomer, bool enabledLocals, string name, string email,
        string websiteUrl, ICollection<TargetGroup> targetGroups, GeoPosition location, string address,
        double maxDistanceKm, int capacity, string infoText)
    {
        var organization = new Organization(enabledNewcomer, enabledLocals, name, email, websiteUrl, targetGroups,
            capacity, infoText);
        organization.ChangeLocation(location, address, maxDistanceKm);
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

    public Task<IEnumerable<Organization>> FindByMandatoryCriteria(bool? enabledNewcomer, bool? enabledLocals,
        GeoPosition userLocation, TargetGroup targetGroup)
    {
        var query = _organizations.AsQueryable();
        if (enabledNewcomer.HasValue)
            query = query.Where(org => org.EnabledNewcomer == enabledNewcomer);
        if (enabledLocals.HasValue)
            query = query.Where(org => org.EnabledLocals == enabledLocals);

        return Task.FromResult(query
            .ToList()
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
