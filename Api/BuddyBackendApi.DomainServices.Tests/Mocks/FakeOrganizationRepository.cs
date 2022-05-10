using System;
using System.Collections.Generic;
using System.IO;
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
    private readonly ICollection<Organization> _organizations = new List<Organization>();

#region IOrganizationRepo implementation
    public Task<Organization> CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, string address, double maxDistanceKm, int capacity)
    {
        var organization = new Organization(name, email, providedPurposes, location, address, maxDistanceKm, capacity);
        _organizations.Add(organization);
        return Task.FromResult(organization);
    }

    public Task<IEnumerable<Organization>> FindAll()
    {
        return Task.FromResult<IEnumerable<Organization>>(_organizations);
    }

    public Task<IEnumerable<Organization>> FindByMandatoryCriteria(GeoPosition userLocation, Purpose purpose)
    {
        return Task.FromResult(_organizations
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm)
            .Where(org => org.ProvidedPurposes.Contains(purpose)));
    }

    public Task<Organization?> FindById(string id)
    {
        return Task.FromResult(_organizations.FirstOrDefault(org => org.Id == id));
    }

    public async Task<Organization> UpdateOrganization(string id, string name, string email,
        ICollection<Purpose> providedPurposes, GeoPosition location, string address, double maxDistanceKm, int capacity)
    {
        var organization = await FindById(id);
        if (organization == null)
        {
            throw new InvalidDataException();
        }

        organization.UpdatedAt = DateTime.UtcNow;
        organization.Name = name;
        organization.Email = email;
        organization.ProvidedPurposes = providedPurposes;
        organization.Location = location;
        organization.Address = address;
        organization.MaxDistanceKm = maxDistanceKm;
        organization.Capacity = capacity;
        return organization;
    }

    public async Task DeleteOrganization(string id)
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

#endregion
}
