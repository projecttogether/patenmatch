using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.ApplicationServices;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/match_query")]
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
        [FromQuery(Name = "redirect_url")] string redirectUrl,
        [FromServices] IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        // If we have no positional data, output error in the ASP.NET format
        var position = await ValidateAndResolveLocation(input);
        if (position == null)
           return apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        var language = LanguageHelpers.ParseFromCode(input.Language);
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email, position, input.TargetGroup,
                                        language, input.IntegrationName);
        await _matchProcessService.SendMatchQueryConfirmationEmail(matchQuery, redirectUrl);

        return Ok();
    }

    [HttpGet("by_token")]
    public async Task<IActionResult> DoMatchProcessByToken([FromQuery(Name = "token")] string token,
        [FromQuery(Name = "redirect_url")] string redirectUrl)
    {
        var matchFound = await _matchProcessService.RunMatchProcessByToken(token);
        var fullRedirectUrl = MatchProcessService.BuildMatchRedirectUrl(redirectUrl, matchFound);

        return Redirect(fullRedirectUrl);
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

        var language = LanguageHelpers.ParseFromCode(input.Language);
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email, position, input.TargetGroup,
                                        language, input.IntegrationName);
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
        if (input.GeoPosition != null)
            return new GeoPosition(input.GeoPosition.Latitude, input.GeoPosition.Longitude);

        try
        {
            if (input.PostalAddress != null)
                return await _matchProcessService.ResolveAddress(input.PostalAddress);
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.GeoPosition), "Invalid postal address");
            return null;
        }

        ModelState.AddModelError(nameof(input.GeoPosition), "Either location or address need to be filled");
        return null;
    }
}
