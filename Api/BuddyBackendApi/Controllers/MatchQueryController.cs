using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class MatchQueryController : ControllerBase
{
    private readonly MatchService _matchService;
    private readonly MatchProcessService _matchProcessService;

    public MatchQueryController(MatchService matchService, MatchProcessService matchProcessService)
    {
        _matchService = matchService;
        _matchProcessService = matchProcessService;
    }

    [HttpPost]
    public async Task<IActionResult> MakeMatch(CreateMatchQueryInput input,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        // If we have no positional data, output error in the ASP.NET format
        var position = await ValidateAndResolveLocation(input);
        if (position == null)
           return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email, position, input.Purpose);
        var matchFound = await _matchProcessService.RunMatchProcess(matchQuery);

        return Ok(new MatchOutput()
        {
            MatchFound = matchFound,
        });
    }

    [HttpPost("result")]
    [ApiKey]
    public async Task<IActionResult> MakeMatchResult(CreateMatchQueryInput input,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        // If we have no positional data, output error in the ASP.NET format
        var position = await ValidateAndResolveLocation(input);
        if (position == null)
            return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email, position, input.Purpose);
        var matches = (await _matchService.FindMatches(matchQuery))
            .OrderByDescending(match => match.Score);

        return Ok(matches.Select(match => new MatchResultOutput()
        {
            Organization = OrganizationOutput.From(match.Organization),
            Score = match.Score,
        }));
    }

    private async Task<GeoPosition?> ValidateAndResolveLocation(CreateMatchQueryInput input)
    {
        if (input.Location != null)
            return new GeoPosition(input.Location.Latitude, input.Location.Longitude);

        try
        {
            if (input.Address != null)
                return await _matchProcessService.ResolveAddress(input.Address);
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.Location), "Invalid postal address");
            return null;
        }

        ModelState.AddModelError(nameof(input.Location), "Either location or address need to be filled");
        return null;
    }
}
