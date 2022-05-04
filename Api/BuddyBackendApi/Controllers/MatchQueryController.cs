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

    [HttpPost("result")]
    public async Task<IActionResult> Create(CreateMatchQueryInput input)
    {
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email,
            new GeoPosition(input.Location.Latitude, input.Location.Longitude),
            input.Purpose);
        var matches = await _matchService.FindMatches(matchQuery);

        return Ok(matches.Select(match => new MatchResultOutput()
        {
            Organization = OrganizationOutput.From(match.Organization),
            Score = match.Score,
        }));
    }
}
