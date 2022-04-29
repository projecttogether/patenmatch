using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class PurposeController : ControllerBase
{
    /// <summary>
    /// Returns all available purposes
    /// </summary>
    /// <returns>All available purposes</returns>
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(PurposeNames.GetAll().Select(item =>
        {
            var (id, name) = item;
            return new PurposeOutput()
            {
                Id = id,
                Name = name,
            };
        }));
    }
}
