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
    public IActionResult Create(CreateOrganizationInput input)
    {
        var organization = _organizationRepository.CreateOrganization(input.Name, input.EMail, input.ProvidedPurposes,
            input.Location, input.Capacity);
        return Ok(OrganizationOutput.From(organization));
    }

    [HttpGet]
    public IActionResult FindAll()
    {
        var organizations = _organizationRepository.FindAll();
        return Ok(organizations.Select(OrganizationOutput.From));
    }

    /// <summary>
    /// Finds an organization by its ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public IActionResult FindById(string id)
    {
        var organization = _organizationRepository.FindById(id);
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
    public IActionResult Delete(string id)
    {
        _organizationRepository.DeleteOrganization(id);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(string id, CreateOrganizationInput input)
    {
        var organization = _organizationRepository.UpdateOrganization(id, input.Name, input.EMail,
            input.ProvidedPurposes, input.Location, input.Capacity);

        return Ok(organization);
    }
}
