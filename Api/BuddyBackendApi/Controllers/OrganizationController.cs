using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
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
        var organization = _organizationRepository.CreateOrganization(input.Name, input.EMail, input.ProvidedPurposes, input.Location, 100);
        return Ok(organization); // TODO
    }

    [HttpGet]
    public IActionResult FindAll()
    {
        var organizations = _organizationRepository.FindAll();
        return Ok(organizations.Select(OrganizationOutput.From));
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
}
