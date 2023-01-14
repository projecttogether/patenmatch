using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/locals")]
[ApiVersion("1.0")]
public class LocalsController : ControllerBase
{
    private readonly MatchService _matchService;

    public LocalsController(MatchService matchService)
    {
        _matchService = matchService;
    }

    /// <summary>
    /// Retrieves the match results for a locals query
    /// </summary>
    /// <param name="zipCode">Zip code to search in</param>
    /// <param name="targetGroup">Target group that is addressed</param>
    /// <returns>List of matching organizations, ordered by their score</returns>
    [HttpGet("match_results")]
    public async Task<IActionResult> FindMatches([FromQuery(Name = "zip_code")] int zipCode,
        [FromQuery(Name = "target_group")] TargetGroup targetGroup)
    {
        var matchResults = await _matchService.FindMatches(zipCode, targetGroup);

        return Ok(matchResults.Select(matchResult => LocalsOrganizationOutput.From(matchResult.Organization)));
    }
}
