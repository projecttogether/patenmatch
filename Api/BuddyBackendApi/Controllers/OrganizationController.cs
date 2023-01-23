using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class OrganizationController : ControllerBase
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly OrganizationService _organizationService;

    public OrganizationController(IOrganizationRepository organizationRepository,
        OrganizationService organizationService)
    {
        _organizationRepository = organizationRepository;
        _organizationService = organizationService;
    }

    [HttpPost]
    [ApiKey]
    public async Task<IActionResult> Create(CreateOrganizationInput input,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        if (!ValidateWebsiteUrl(input.WebsiteUrl))
            return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        try
        {
            var organization = await _organizationService.CreateOrganization(input.EnabledNewcomer,
                input.EnabledLocals, input.Name, input.Email, input.WebsiteUrl, input.TargetGroups, input.Capacity,
                input.InfoText);

            // If address and maxDistance are passed, change the location
            if (input.Address != null && input.MaxDistance != null)
            {
                await _organizationService.ChangeOrganizationLocation(organization.Id, input.Address,
                    input.MaxDistance.Value);
            }

            await UploadLogoIfExists(input.LogoDataBase64, organization.Id);

            return Ok(OrganizationOutput.From(organization));
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.Address), "Invalid postal address");
            return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
        }
    }

    [HttpGet]
    [ApiKey]
    public async Task<IActionResult> FindAll()
    {
        var organizations = await _organizationRepository.FindAll();
        return Ok(organizations.Select(org => OrganizationOutput.From(org)));
    }

    /// <summary>
    /// Returns a list of organizations for the generated privacy policy list
    /// </summary>
    /// <returns></returns>
    [HttpGet("for_privacy_policy")]
    public async Task<IActionResult> FindAllForPrivacyPolicy()
    {
        var organizations = await _organizationRepository.FindAll();
        return Ok(organizations.Select(org => new OrganizationPrivacyPolicyOutput
        {
            Name = org.Name
        }));
    }

    /// <summary>
    /// Finds an organization by its ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ApiKey]
    public async Task<IActionResult> FindById(Guid id)
    {
        var organization = await _organizationRepository.FindById(id);
        if (organization == null)
            return NotFound();

        return Ok(OrganizationOutput.From(organization, _organizationService.GetOrganizationLogo(organization.Id)));
    }

    /// <summary>
    /// Idempotently deletes an organization
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    [ApiKey]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _organizationRepository.DeleteOrganization(id);
        return Ok();
    }

    [HttpPut("{id}")]
    [ApiKey]
    public async Task<IActionResult> Update(Guid id, CreateOrganizationInput input,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        if (!ValidateWebsiteUrl(input.WebsiteUrl))
            return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        try
        {
            var organization = await _organizationService.UpdateOrganization(id, input.EnabledNewcomer,
                input.EnabledLocals, input.Name, input.Email, input.WebsiteUrl, input.TargetGroups, input.Capacity,
                input.InfoText);

            // If address and maxDistance are passed, change the location
            if (input.Address != null && input.MaxDistance != null)
            {
                await _organizationService.ChangeOrganizationLocation(organization.Id, input.Address,
                    input.MaxDistance.Value);
            }

            await UploadLogoIfExists(input.LogoDataBase64, organization.Id);

            return Ok(OrganizationOutput.From(organization));
        }
        catch (OrganizationNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.Address), "Invalid postal address");
            return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
        }
    }

    private bool ValidateWebsiteUrl(string websiteUrl)
    {
        if (websiteUrl.Length > 0 && !Uri.TryCreate(websiteUrl, UriKind.Absolute, out _))
        {
            ModelState.AddModelError(nameof(websiteUrl), "Invalid website url");
            return false;
        }

        return true;
    }

    private async Task UploadLogoIfExists(string? logoDataBase64, Guid organizationId)
    {
        if (logoDataBase64 != null)
        {
            var logoData = Convert.FromBase64String(logoDataBase64);
            await _organizationService.UploadLogo(organizationId, new MemoryStream(logoData),
                "image/webp");
        }
    }
}
