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
    public IActionResult Create(CreateMatchQueryInput queryInput)
    {
        var matchQuery = new MatchQuery(
            new GeoPosition(queryInput.Location.Latitude, queryInput.Location.Longitude),
            queryInput.Purpose);
        var matches = _matchService.FindMatches(matchQuery);

        return Ok(matches.Select(match => new MatchResultOutput()
        {
            Organization = OrganizationOutput.From(match.Organization),
            Score = match.Score,
        }));
    }
}
