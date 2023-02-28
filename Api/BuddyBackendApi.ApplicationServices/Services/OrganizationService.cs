using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.ApplicationServices.Services;

public class OrganizationService
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IGeoResolveService _geoResolveService;
    private readonly IOrganizationLogoUploadService _organizationLogoUploadService;
    private readonly IImageConvertScaleService _imageConvertScaleService;

    private const int MaxLogoWidth = 128;
    private const int MaxLogoHeight = 128;

    public OrganizationService(IOrganizationRepository organizationRepository, IGeoResolveService geoResolveService,
        IOrganizationLogoUploadService organizationLogoUploadService, IImageConvertScaleService imageConvertScaleService)
    {
        _organizationRepository = organizationRepository;
        _geoResolveService = geoResolveService;
        _organizationLogoUploadService = organizationLogoUploadService;
        _imageConvertScaleService = imageConvertScaleService;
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
    /// <param name="capacity"></param>
    /// <param name="infoText"></param>
    /// <returns></returns>
    public async Task<Organization> CreateOrganization(bool enabledNewcomer, bool enabledLocals, string name,
        string email, string websiteUrl, ICollection<TargetGroup> targetGroups, int capacity, string infoText)
    {
        var organization = new Organization(enabledNewcomer, enabledLocals, name, email, websiteUrl, targetGroups,
            capacity, infoText);

        await _organizationRepository.Create(organization);
        return organization;
    }

    /// <summary>
    /// Changes an organization's location attributes
    /// </summary>
    /// <param name="organizationId">Organization Id</param>
    /// <param name="address">New address (null for a global organization)</param>
    /// <param name="maxDistanceKm">New max km distance (null for a global organization)</param>
    /// <exception cref="OrganizationNotFoundException"></exception>
    public async Task ChangeOrganizationLocation(Guid organizationId, string? address, double? maxDistanceKm)
    {
        var organization = await _organizationRepository.FindById(organizationId);
        if (organization == null)
            throw new OrganizationNotFoundException();

        if (address != null && maxDistanceKm.HasValue)
        {
            // Resolve address into geo coordinates
            var location = await _geoResolveService.ResolveAddress(address);
            organization.ChangeLocation(location, address, maxDistanceKm.Value);
        }
        else
        {
            organization.ChangeLocationToGlobal();
        }

        organization.UpdatedAt = DateTime.UtcNow;
        await _organizationRepository.Update(organization);
    }

    /// <summary>
    /// Updates an organization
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
    public async Task<Organization> UpdateOrganization(Guid id, bool enabledNewcomer, bool enabledLocals, string name,
        string email, string websiteUrl, ICollection<TargetGroup> targetGroups, int capacity, string infoText)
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

        organization.UpdatedAt = DateTime.UtcNow;

        await _organizationRepository.Update(organization);
        return organization;
    }

    public async Task UploadLogo(Guid organizationId, Stream data)
    {
        var organization = await _organizationRepository.FindById(organizationId);
        if (organization == null)
            throw new OrganizationNotFoundException();

        // Convert logo to target format and scale
        var (convertedLogo, mimeType) = _imageConvertScaleService.ConvertAndScale(data, MaxLogoWidth, MaxLogoHeight);

        // Delete logo if one exists already
        if (organization.LogoId.HasValue)
            await _organizationLogoUploadService.DeleteLogo(organization.LogoId.Value);

        // Upload logo to blob storage (e.g. S3)
        organization.LogoId = await _organizationLogoUploadService.UploadLogo(convertedLogo, mimeType);

        await _organizationRepository.Update(organization);
    }

    public string? GetOrganizationLogo(Organization organization)
    {
        if (!organization.LogoId.HasValue)
            return null;

        return _organizationLogoUploadService.GetLogoUrl(organization.LogoId.Value);
    }
}
