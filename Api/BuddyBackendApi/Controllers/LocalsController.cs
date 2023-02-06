using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/locals")]
[ApiVersion("1.0")]
public class LocalsController : ControllerBase
{
    private readonly MatchService _matchService;
    private readonly OrganizationContactService _organizationContactService;

    private readonly IOptions<ApiBehaviorOptions> _apiBehaviorOptions;

    public LocalsController(MatchService matchService, OrganizationContactService organizationContactService,
        IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        _matchService = matchService;
        _organizationContactService = organizationContactService;
        _apiBehaviorOptions = apiBehaviorOptions;
    }

    /// <summary>
    /// Retrieves the match results for a locals query
    /// </summary>
    /// <param name="zipCode">Zip code to search in</param>
    /// <param name="targetGroups">Target group that is addressed</param>
    /// <returns>List of matching organizations, ordered by their score</returns>
    [HttpGet("match_results")]
    public async Task<IActionResult> FindMatches([FromQuery(Name = "zip_code")] int zipCode,
        [FromQuery(Name = "target_group")] IEnumerable<TargetGroup> targetGroups)
    {
        try
        {
            var matchResults = await _matchService.FindMatches(zipCode, targetGroups);
            return Ok(matchResults.Select(matchResult => LocalsOrganizationOutput.From(matchResult.Organization,
                matchResult.LogoUrl)));
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(zipCode), "Invalid zip code");
        }

        return _apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
    }

    /// <summary>
    /// Contacts the organization with the contact data provided by the local
    /// </summary>
    /// <param name="input">Request body</param>
    /// <returns></returns>
    [HttpPost("contact")]
    public async Task<IActionResult> ContactOrganization(CreateContactLocalsOrganizationInput input)
    {
        var contactData = new LocalContactData(input.FirstName, input.LastName, input.Email, input.ZipCode,
            input.SpokenLanguages, LanguageHelpers.ParseFromCode(input.Language), input.TargetGroups);

        try
        {
            await _organizationContactService.ContactOrganization(contactData, input.OrganizationId,
                input.CaptchaToken);
            return Ok();
        }
        catch (OrganizationNotFoundException)
        {
            ModelState.AddModelError(nameof(input.OrganizationId), "Invalid organization id");
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.ZipCode), "Invalid zip code");
        }
        catch (InvalidTokenException)
        {
            ModelState.AddModelError(nameof(input.CaptchaToken), "Invalid captcha token");
        }

        return _apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
    }
}
