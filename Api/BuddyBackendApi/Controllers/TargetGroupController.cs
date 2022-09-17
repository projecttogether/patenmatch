using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/target_group")]
[ApiVersion("1.0")]
public class TargetGroupController : ControllerBase
{
    private readonly II18NService _i18NService;

    public TargetGroupController(II18NService i18NService)
    {
        _i18NService = i18NService;
    }

    /// <summary>
    /// Returns all available target groups
    /// </summary>
    /// <param name="languageCode">Language code to output the target group in</param>
    /// <returns>All available target groups</returns>
    [HttpGet]
    public IActionResult GetAll([FromQuery(Name = "language")] string? languageCode)
    {
        var language = LanguageHelpers.ParseFromCode(languageCode);

        return Ok(TargetGroupNames.GetAll().Select(item =>
        {
            var (id, info) = item;
            return new TargetGroupOutput()
            {
                Id = id,
                Name = _i18NService.Translate(info.Name, language),
                Description = _i18NService.Translate(info.Description, language),
            };
        }));
    }
}
