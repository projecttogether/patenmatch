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
            // If address and maxDistance are not passed, create a global organization
            if (input.Address == null || input.MaxDistance == null)
            {
                var organization = await _organizationService.CreateGlobalOrganization(input.EnabledNewcomer,
                    input.EnabledLocals, input.Name, input.Email, input.WebsiteUrl, input.TargetGroups, input.Capacity,
                    input.InfoText);
                return Ok(OrganizationOutput.From(organization));
            }
            else
            {
                var organization = await _organizationService.CreateLocalOrganization(input.EnabledNewcomer,
                    input.EnabledLocals, input.Name, input.Email, input.WebsiteUrl, input.TargetGroups, input.Address,
                    input.MaxDistance.Value, input.Capacity, input.InfoText);
                return Ok(OrganizationOutput.From(organization));
            }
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
        return Ok(organizations.Select(OrganizationOutput.From));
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

        return Ok(OrganizationOutput.From(organization));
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
            // If address and maxDistance are not passed, update as a global organization
            if (input.Address == null || input.MaxDistance == null)
            {
                var organization = await _organizationService.UpdateAsGlobalOrganization(id, input.EnabledNewcomer,
                    input.EnabledLocals, input.Name, input.Email, input.WebsiteUrl, input.TargetGroups, input.Capacity,
                    input.InfoText);
                return Ok(OrganizationOutput.From(organization));
            }
            else
            {
                // Otherwise, update as a local organization
                var organization = await _organizationService.UpdateAsLocalOrganization(id, input.EnabledNewcomer,
                    input.EnabledLocals, input.Name, input.Email, input.WebsiteUrl, input.TargetGroups, input.Address,
                    input.MaxDistance.Value, input.Capacity, input.InfoText);

                return Ok(OrganizationOutput.From(organization));
            }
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
}
