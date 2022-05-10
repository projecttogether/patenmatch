using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services;

/// <summary>
/// Implements the match process use case
/// </summary>
public class MatchProcessService
{
    private readonly MatchService _matchService;
    private readonly IGeoResolveService _geoResolveService;
    private readonly IEmailService _emailService;

    public MatchProcessService(MatchService matchService, IGeoResolveService geoResolveService,
        IEmailService emailService)
    {
        _matchService = matchService;
        _geoResolveService = geoResolveService;
        _emailService = emailService;
    }

    /// <summary>
    /// Resolves an address to geo coordinates
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>Geo coordinates</returns>
    public Task<GeoPosition> ResolveAddress(string address)
    {
        return _geoResolveService.ResolvePlz(int.Parse(address));
    }

    /// <summary>
    /// Launches a match process (finding a matching organization, notifying the organization via email)
    /// </summary>
    /// <param name="matchQuery"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If both matchQuery.Location and matchQuery.Address are invalid</exception>
    public async Task<bool> RunMatchProcess(MatchQuery matchQuery)
    {
        var topMatch = await _matchService.FindTopMatch(matchQuery);
        if (topMatch == null)
            return false;

        // Send mail in case of a successful match
        _emailService.SendMatchResultToOrganization(matchQuery, topMatch.Organization);
        return true;
    }
}
