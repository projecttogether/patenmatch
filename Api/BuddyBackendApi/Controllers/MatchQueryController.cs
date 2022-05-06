using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class MatchQueryController : ControllerBase
{
    private readonly MatchService _matchService;

    public MatchQueryController(MatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok("hello");
    }

    [HttpPost]
    public async Task<IActionResult> MakeMatch(CreateMatchQueryInput input)
    {
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email,
            new GeoPosition(input.Location.Latitude, input.Location.Longitude),
            input.Purpose);

        var topMatch = await _matchService.FindTopMatch(matchQuery);

        // TODO: Send email

        return Ok(new MatchOutput()
        {
            MatchFound = (topMatch != null),
        });
    }

    [HttpPost("result")]
    [ApiKey]
    public async Task<IActionResult> MakeMatchResult(CreateMatchQueryInput input)
    {
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email,
            new GeoPosition(input.Location.Latitude, input.Location.Longitude),
            input.Purpose);
        var matches = (await _matchService.FindMatches(matchQuery))
            .OrderByDescending(match => match.Score);

        return Ok(matches.Select(match => new MatchResultOutput()
        {
            Organization = OrganizationOutput.From(match.Organization),
            Score = match.Score,
        }));
    }
}
