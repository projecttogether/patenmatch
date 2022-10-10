using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.ApplicationServices.Services;

public class OrganizationService
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IGeoResolveService _geoResolveService;

    public OrganizationService(IOrganizationRepository organizationRepository, IGeoResolveService geoResolveService)
    {
        _organizationRepository = organizationRepository;
        _geoResolveService = geoResolveService;
    }

    /// <summary>
    /// Creates a locally active organization based on an address
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="targetGroups"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> CreateLocalOrganization(bool enabled, string name, string email,
        ICollection<TargetGroup> targetGroups, string address, double maxDistanceKm, int capacity)
    {
        // Resolve address into geo coordinates
        var location = await _geoResolveService.ResolveAddress(address);

        var organization = new Organization(enabled, name, email, targetGroups, location, address,
            maxDistanceKm, capacity);
        await _organizationRepository.Create(organization);
        return organization;
    }

    /// <summary>
    /// Creates a globally active organization
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="targetGroups"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> CreateGlobalOrganization(bool enabled, string name, string email,
        ICollection<TargetGroup> targetGroups, int capacity)
    {
        var organization = new Organization(enabled, name, email, targetGroups, capacity);
        await _organizationRepository.Create(organization);
        return organization;
    }

    /// <summary>
    /// Updates a locally active organization
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="targetGroups"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> UpdateAsLocalOrganization(Guid id, bool enabled, string name, string email,
        ICollection<TargetGroup> targetGroups, string address, double maxDistanceKm, int capacity)
    {
        // Resolve address into geo coordinates
        var location = await _geoResolveService.ResolveAddress(address);

        var organization = await _organizationRepository.FindById(id);
        if (organization == null)
            throw new OrganizationNotFoundException();

        organization.Enabled = enabled;
        organization.Name = name;
        organization.Email = email;
        organization.TargetGroups = targetGroups;
        organization.Location = location;
        organization.Address = address;
        organization.MaxDistanceKm = maxDistanceKm;
        organization.Capacity = capacity;

        organization.UpdatedAt = DateTime.UtcNow;

        await _organizationRepository.Update(organization);
        return organization;
    }

    /// <summary>
    /// Updates a globally active organization
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="targetGroups"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> UpdateAsGlobalOrganization(Guid id, bool enabled, string name, string email,
        ICollection<TargetGroup> targetGroups,
        int capacity)
    {
        var organization = await _organizationRepository.FindById(id);
        if (organization == null)
            throw new OrganizationNotFoundException();

        organization.Enabled = enabled;
        organization.Name = name;
        organization.Email = email;
        organization.TargetGroups = targetGroups;
        organization.Capacity = capacity;
        organization.MakeGlobal();

        organization.UpdatedAt = DateTime.UtcNow;

        await _organizationRepository.Update(organization);
        return organization;
    }
}
