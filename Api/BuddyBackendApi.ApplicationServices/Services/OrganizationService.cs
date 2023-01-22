using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.ApplicationServices.Services;

// TODO: Refactor these methods to be more domain-centric (e.g. use proper domain methods to avoid the anemic domain model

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
    /// <param name="enabledNewcomer"></param>
    /// <param name="enabledLocals"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="websiteUrl"></param>
    /// <param name="targetGroups"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <param name="infoText"></param>
    /// <returns></returns>
    public async Task<Organization> CreateLocalOrganization(bool enabledNewcomer, bool enabledLocals, string name,
        string email, string websiteUrl, ICollection<TargetGroup> targetGroups, string address, double maxDistanceKm,
        int capacity, string infoText)
    {
        // Resolve address into geo coordinates
        var location = await _geoResolveService.ResolveAddress(address);

        var organization = new Organization(enabledNewcomer, enabledLocals, name, email, websiteUrl, targetGroups,
            capacity, infoText);
        organization.ChangeLocation(location, address, maxDistanceKm);

        await _organizationRepository.Create(organization);
        return organization;
    }

    /// <summary>
    /// Creates a globally active organization
    /// </summary>
    /// <param name="enabledLocals"></param>
    /// <param name="name"></param>
    /// <param name="websiteUrl"></param>
    /// <param name="email"></param>
    /// <param name="targetGroups"></param>
    /// <param name="capacity"></param>
    /// <param name="enabledNewcomer"></param>
    /// <param name="infoText"></param>
    /// <returns></returns>
    public async Task<Organization> CreateGlobalOrganization(bool enabledNewcomer, bool enabledLocals, string name,
        string email, string websiteUrl, ICollection<TargetGroup> targetGroups, int capacity, string infoText)
    {
        var organization = new Organization(enabledNewcomer, enabledLocals, name, email, websiteUrl, targetGroups,
            capacity, infoText);
        organization.MakeGlobal();

        await _organizationRepository.Create(organization);
        return organization;
    }

    /// <summary>
    /// Updates a locally active organization
    /// </summary>
    /// <param name="id"></param>
    /// <param name="enabledNewcomer"></param>
    /// <param name="enabledLocals"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="websiteUrl"></param>
    /// <param name="targetGroups"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <param name="infoText"></param>
    /// <returns></returns>
    public async Task<Organization> UpdateAsLocalOrganization(Guid id, bool enabledNewcomer, bool enabledLocals,
        string name, string email, string websiteUrl, ICollection<TargetGroup> targetGroups, string address,
        double maxDistanceKm, int capacity, string infoText)
    {
        // Resolve address into geo coordinates
        var location = await _geoResolveService.ResolveAddress(address);

        var organization = await _organizationRepository.FindById(id);
        if (organization == null)
            throw new OrganizationNotFoundException();

        organization.ChangeLocation(location, address, maxDistanceKm);

        organization.EnabledNewcomer = enabledNewcomer;
        organization.EnabledLocals = enabledLocals;
        organization.Name = name;
        organization.Email = email;
        organization.WebsiteUrl = websiteUrl;
        organization.TargetGroups = targetGroups;
        organization.Capacity = capacity;
        organization.InfoText = infoText;

        organization.UpdatedAt = DateTime.UtcNow;

        await _organizationRepository.Update(organization);
        return organization;
    }

    /// <summary>
    /// Updates a globally active organization
    /// </summary>
    /// <param name="id"></param>
    /// <param name="enabledNewcomer"></param>
    /// <param name="enabledLocals"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="websiteUrl"></param>
    /// <param name="targetGroups"></param>
    /// <param name="capacity"></param>
    /// <param name="infoText"></param>
    /// <returns></returns>
    public async Task<Organization> UpdateAsGlobalOrganization(Guid id, bool enabledNewcomer, bool enabledLocals,
        string name, string email, string websiteUrl, ICollection<TargetGroup> targetGroups, int capacity,
        string infoText)
    {
        var organization = await _organizationRepository.FindById(id);
        if (organization == null)
            throw new OrganizationNotFoundException();

        organization.EnabledNewcomer = enabledNewcomer;
        organization.EnabledLocals = enabledLocals;
        organization.Name = name;
        organization.Email = email;
        organization.WebsiteUrl = websiteUrl;
        organization.TargetGroups = targetGroups;
        organization.Capacity = capacity;
        organization.InfoText = infoText;
        organization.MakeGlobal();

        organization.UpdatedAt = DateTime.UtcNow;

        await _organizationRepository.Update(organization);
        return organization;
    }
}
