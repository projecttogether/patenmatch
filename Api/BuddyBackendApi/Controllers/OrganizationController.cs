using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiKey]
public class OrganizationController : ControllerBase
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IGeoResolveService _geoResolveService;

    public OrganizationController(IOrganizationRepository organizationRepository, IGeoResolveService geoResolveService)
    {
        _organizationRepository = organizationRepository;
        _geoResolveService = geoResolveService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrganizationInput input,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        try
        {
            // Resolve address into geo coordinates
            var location = await _geoResolveService.ResolveAddress(input.Address);

            // Create organization
            var organization = await _organizationRepository.CreateOrganization(input.Name, input.Email,
                input.ProvidedPurposes, location, input.Address, input.MaxDistance, input.Capacity);
            return Ok(OrganizationOutput.From(organization));
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.Address), "Invalid postal address");
            return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
        }
    }

    [HttpGet]
    public async Task<IActionResult> FindAll()
    {
        var organizations = await _organizationRepository.FindAll();
        return Ok(organizations.Select(OrganizationOutput.From));
    }

    /// <summary>
    /// Finds an organization by its ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> FindById(string id)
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
    public async Task<IActionResult> Delete(string id)
    {
        await _organizationRepository.DeleteOrganization(id);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, CreateOrganizationInput input,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        try
        {
            // Resolve address into geo coordinates
            var location = await _geoResolveService.ResolveAddress(input.Address);

            // Create organization
            var organization = await _organizationRepository.UpdateOrganization(id, input.Name, input.Email,
                input.ProvidedPurposes, location, input.Address, input.MaxDistance, input.Capacity);

            return Ok(organization);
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
}
