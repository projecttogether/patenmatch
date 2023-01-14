using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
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
    private readonly ITemplateService _templateService;
    private readonly IOptions<ApiBehaviorOptions> _apiBehaviorOptions;

    public MatchQueryController(MatchService matchService, MatchProcessService matchProcessService,
        ITemplateService templateService, IOptions<ApiBehaviorOptions> apiBehaviorOptions)
    {
        _matchService = matchService;
        _matchProcessService = matchProcessService;
        _templateService = templateService;
        _apiBehaviorOptions = apiBehaviorOptions;
    }

    [HttpPost]
    public async Task<IActionResult> MakeMatch(CreateMatchQueryInput input,
        [FromQuery(Name = "redirect_url")] string redirectUrl)
    {
        // Reject not accepted privacy policy
        // From neither a legal nor a technical perspective this is required,
        // but it makes the process more explicit.
        if (!input.AcceptPrivacyPolicy)
        {
            ModelState.AddModelError(nameof(input.AcceptPrivacyPolicy), "Privacy policy not accepted");
            return _apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
        }

        // If we have no positional data, output error in the ASP.NET format
        var position = await ValidateAndResolveLocation(input);
        if (position == null)
           return _apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        var language = LanguageHelpers.ParseFromCode(input.Language);
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email, position, input.PostalAddress!,
                input.TargetGroup, language, input.IntegrationName, input.IntegrationUrl);
        await _matchProcessService.SendMatchQueryConfirmationEmail(matchQuery, redirectUrl);

        return Ok();
    }

    [HttpGet("by_token")]
    public async Task<IActionResult> DoMatchProcessByToken([FromQuery(Name = "token")] string token,
        [FromQuery(Name = "redirect_url")] string redirectUrl)
    {
        try
        {
            var matchFound = await _matchProcessService.RunMatchProcessByToken(token);
            var fullRedirectUrl = MatchProcessService.BuildMatchRedirectUrl(redirectUrl, matchFound);

            return Redirect(fullRedirectUrl);
        }
        catch (InvalidTokenException)
        {
            ModelState.AddModelError(nameof(token), "Invalid token");
            return _apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);
        }
        catch (TokenExpiredException<MatchQuery> e)
        {
            var templateContent = _templateService.RenderTemplate("Web/TokenExpired.html.liquid",
                e.DataObject.Language, RenderMode.Html, null);

            return Content(templateContent, "text/html");
        }
    }

    [HttpPost("result")]
    [ApiKey]
    public async Task<IActionResult> MakeMatchResult(CreateMatchQueryInput input)
    {
        // If we have no positional data, output error in the ASP.NET format
        var position = await ValidateAndResolveLocation(input);
        if (position == null)
            return _apiBehaviorOptions.Value.InvalidModelStateResponseFactory(ControllerContext);

        var language = LanguageHelpers.ParseFromCode(input.Language);
        var matchQuery = new MatchQuery(input.FirstName, input.LastName, input.Email, position, input.PostalAddress!,
            input.TargetGroup, language, input.IntegrationName, input.IntegrationUrl);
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
        try
        {
            if (input.PostalAddress != null)
                return await _matchProcessService.ResolveAddress(input.PostalAddress);
        }
        catch (InvalidPostalAddressException)
        {
            ModelState.AddModelError(nameof(input.PostalAddress), "Invalid postal address");
            return null;
        }

        ModelState.AddModelError(nameof(input.PostalAddress), "No postal address provided");
        return null;
    }
}
