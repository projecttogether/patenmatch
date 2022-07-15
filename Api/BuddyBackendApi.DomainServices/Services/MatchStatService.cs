using System.Security.Cryptography;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.DomainServices.Services;

/// <summary>
/// Service that manages match stats
/// </summary>
public class MatchStatService
{
    private readonly IMatchStatRepository _matchStatRepository;

    public MatchStatService(IMatchStatRepository matchStatRepository)
    {
        _matchStatRepository = matchStatRepository;
    }

    /// <summary>
    /// Randomizes and stores a match stat
    /// </summary>
    /// <param name="matchQuery"></param>
    /// <param name="matchedOrganization"></param>
    public async Task StoreMatchStat(MatchQuery matchQuery, Organization? matchedOrganization)
    {
        var randomizedLocation = RandomizeLocation(matchQuery.Location);
        var matchStat = new MatchStat(matchQuery.FirstName, matchQuery.LastName, matchQuery.Email,
            randomizedLocation, matchQuery.TargetGroup, matchQuery.IntegrationName, matchQuery.IntegrationUrl,
            matchedOrganization?.Id);

        await _matchStatRepository.Create(matchStat);
    }

    /// <summary>
    /// Randomizes a given location
    /// </summary>
    /// <param name="location">Position you want to randomized</param>
    /// <returns>The randomized location</returns>
    private static GeoPosition RandomizeLocation(GeoPosition location)
    {
        // Fuzz by approx 10km
        var lat = location.Latitude + 0.09 * RandDouble();
        var lon = location.Longitude + 0.09 * RandDouble();

        return new GeoPosition(lat, lon);
    }

    /// <summary>
    /// Returns a value between -1.0 and 1.0
    /// </summary>
    private static double RandDouble()
    {
        const int limit = 1000000;
        var randInt = RandomNumberGenerator.GetInt32(-limit, limit);
        var randDouble = (double)randInt / limit;
        return randDouble;
    }
}
