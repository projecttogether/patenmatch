using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.ApplicationServices;

namespace BuddyBackendApi.DomainServices.Services;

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
    /// <param name="providedPurposes"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> CreateLocalOrganization(string name, string email,
        ICollection<Purpose> providedPurposes, string address, double maxDistanceKm, int capacity)
    {
        // Resolve address into geo coordinates
        var location = await _geoResolveService.ResolveAddress(address);

        var organization = new Organization(name, email, providedPurposes, location, address, maxDistanceKm, capacity);
        await _organizationRepository.PersistOrganization(organization);
        return organization;
    }

    /// <summary>
    /// Creates a globally active organization
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="providedPurposes"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> CreateGlobalOrganization(string name, string email,
        ICollection<Purpose> providedPurposes, int capacity)
    {
        var organization = new Organization(name, email, providedPurposes, capacity);
        await _organizationRepository.PersistOrganization(organization);
        return organization;
    }

    /// <summary>
    /// Updates a locally active organization
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="providedPurposes"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> UpdateAsLocalOrganization(string id, string name, string email,
        ICollection<Purpose> providedPurposes, string address, double maxDistanceKm, int capacity)
    {
        // Resolve address into geo coordinates
        var location = await _geoResolveService.ResolveAddress(address);

        var organization = new Organization(name, email, providedPurposes, location, address, maxDistanceKm, capacity)
        {
            Id = id
        };

        await _organizationRepository.PersistOrganization(organization);
        return organization;
    }

    /// <summary>
    /// Updates a globally active organization
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="providedPurposes"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public async Task<Organization> UpdateAsGlobalOrganization(string id, string name, string email, ICollection<Purpose> providedPurposes,
        int capacity)
    {
        var organization = new Organization(name, email, providedPurposes, capacity)
        {
            Id = id
        };

        await _organizationRepository.PersistOrganization(organization);
        return organization;
    }
}
