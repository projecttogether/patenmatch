using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiKey]
public class OrganizationController : ControllerBase
{
    private readonly IOrganizationRepository _organizationRepository;

    public OrganizationController(IOrganizationRepository organizationRepository)
    {
        _organizationRepository = organizationRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrganizationInput input)
    {
        var organization = await _organizationRepository.CreateOrganization(input.Name, input.Email, input.ProvidedPurposes,
            input.Location, input.MaxDistance, input.Capacity);
        return Ok(OrganizationOutput.From(organization));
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
    public async Task<IActionResult> Update(string id, CreateOrganizationInput input)
    {
        try
        {
            var organization = await _organizationRepository.UpdateOrganization(id, input.Name, input.Email,
                input.ProvidedPurposes, input.Location, input.MaxDistance, input.Capacity);

            return Ok(organization);
        }
        catch (OrganizationNotFoundException)
        {
            return NotFound();
        }
    }
}
