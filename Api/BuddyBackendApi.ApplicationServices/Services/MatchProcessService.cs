using System.Web;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Interfaces;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.ApplicationServices.Services;

/// <summary>
/// Implements the match process use case
/// </summary>
public class MatchProcessService
{
    private readonly MatchService _matchService;
    private readonly MatchQueryTokenService _matchQueryTokenService;
    private readonly MatchStatService _matchStatService;
    private readonly IGeoResolveService _geoResolveService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSendService _emailSendService;
    private readonly IUrlGenerator _urlGenerator;

    public MatchProcessService(MatchService matchService, MatchQueryTokenService matchQueryTokenService,
        MatchStatService matchStatService, IGeoResolveService geoResolveService,
        IEmailTemplateService emailTemplateService, IEmailSendService emailSendService,
        IUrlGenerator urlGenerator)
    {
        _matchService = matchService;
        _matchQueryTokenService = matchQueryTokenService;
        _matchStatService = matchStatService;
        _geoResolveService = geoResolveService;
        _emailTemplateService = emailTemplateService;
        _emailSendService = emailSendService;
        _urlGenerator = urlGenerator;
    }

    /// <summary>
    /// Resolves an address to geo coordinates
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>Geo coordinates</returns>
    public Task<GeoPosition> ResolveAddress(string address)
    {
        return _geoResolveService.ResolveAddress(address);
    }

    /// <summary>
    /// Sends a confirmation email to verify the email address. The token that is sent via email
    /// contains all information about the MatchQuery
    /// </summary>
    /// <param name="matchQuery">MatchQuery you want to send the confirm email for</param>
    /// <param name="redirectUrl">URL to redirect back to</param>
    public async Task SendMatchQueryConfirmationEmail(MatchQuery matchQuery, string redirectUrl)
    {
        var token = _matchQueryTokenService.EncodeTokenForMatchQuery(matchQuery);
        var confirmUrl = _urlGenerator.GenerateMatchConfirmUrl(token, redirectUrl);

        var formattedEmail = _emailTemplateService.FormatMatchQueryConfirmationToUser(confirmUrl, matchQuery);
        await _emailSendService.Send(matchQuery.Email, formattedEmail.Subject, formattedEmail.HtmlContent,
            formattedEmail.TextContent);
    }

    /// <summary>
    /// Launches a match process (finding a matching organization, notifying the organization via email)
    /// </summary>
    /// <param name="matchQuery"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If both matchQuery.Location and matchQuery.Address are invalid</exception>
    public async Task<bool> RunMatchProcess(MatchQuery matchQuery)
    {
        // Find best match
        var topMatch = await _matchService.FindTopMatch(matchQuery);

        // If the match has already been processed (i.e. send a mail), stop here and just return the result
        // as we expect to already have sent an email to the org
        if (await _matchStatService.HasMatchStatForId(matchQuery.Id))
            return topMatch != null;

        // Store some (anonymized) statistics
        await _matchStatService.StoreMatchStat(matchQuery, topMatch?.Organization);

        // If there's no match, we stop here
        if (topMatch == null)
            return false;

        // Send mail in case of a successful match
        var formattedEmail = _emailTemplateService.FormatMatchResultToOrganization(matchQuery, topMatch.Organization);
        await _emailSendService.Send(topMatch.Organization.Email, formattedEmail.Subject, formattedEmail.HtmlContent,
            formattedEmail.TextContent);

        return true;
    }

    /// <summary>
    /// Runs the match process based on a confirmation token from an email
    /// </summary>
    /// <param name="token">Confirmation token</param>
    /// <returns></returns>
    /// <exception cref="InvalidTokenException">Thrown if token is invalid in some way</exception>
    public Task<bool> RunMatchProcessByToken(string token)
    {
        var matchQuery = _matchQueryTokenService.DecodeTokenForMatchQuery(token);
        return RunMatchProcess(matchQuery);
    }

    /// <summary>
    /// Builds a redirect url for a match result with additional parameters
    /// </summary>
    /// <param name="baseRedirectUrl">Base redirect url</param>
    /// <param name="matchFound">true if a match was found, false otherwise</param>
    /// <returns></returns>
    public static string BuildMatchRedirectUrl(string baseRedirectUrl, bool matchFound) // TODO: Move to UrlGenerator
    {
        // Build redirect url and append match_found to communicate that a match has been found
        // and the redirected site can show a result depending on that
        var uriBuilder = new UriBuilder(baseRedirectUrl);
        var query = HttpUtility.ParseQueryString(uriBuilder.Query);
        query["match_found"] = matchFound ? "true" : "false";
        uriBuilder.Query = query.ToString();

        return uriBuilder.ToString();
    }
}
