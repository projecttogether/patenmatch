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
    /// <param name="languageCode">Language code to output the purposes in</param>
    /// <returns>All available purposes</returns>
    [HttpGet]
    public IActionResult GetAll([FromQuery(Name = "language")] string? languageCode)
    {
        var language = LanguageHelpers.ParseFromCode(languageCode);

        return Ok(PurposeNames.GetAll(language).Select(item =>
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
