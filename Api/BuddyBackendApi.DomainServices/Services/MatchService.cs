using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.DomainServices.Services;

/// <summary>
/// A match result pair
/// </summary>
/// <param name="Organization">Matched organization</param>
/// <param name="Score">Score calculated for the Organization</param>
public record MatchResult(Organization Organization, double Score);

/// <summary>
/// Service that finds matches between a MatchQuery and the organization database
/// </summary>
public class MatchService
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly OverallScoreEvaluator _scoreEvaluator;

    public MatchService(IOrganizationRepository organizationRepository, OverallScoreEvaluator scoreEvaluator)
    {
        _organizationRepository = organizationRepository;
        _scoreEvaluator = scoreEvaluator;
    }

    /// <summary>
    /// Finds all suitable matches for a given query
    /// that fulfill the mandatory criteria
    /// </summary>
    /// <param name="matchQuery">Match query</param>
    /// <returns>An enumerable of matches</returns>
    public async Task<IEnumerable<MatchResult>> FindMatches(MatchQuery matchQuery)
    {
        var organizations = await _organizationRepository.FindByMandatoryCriteria(true,
            matchQuery.Location, matchQuery.TargetGroup);

        return organizations.Select(organization =>
        {
            var score = _scoreEvaluator.Evaluate(matchQuery, organization);
            return new MatchResult(organization, score);
        });
    }

    /// <summary>
    /// Finds the most suitable match for a given query
    /// </summary>
    /// <param name="matchQuery">Match query</param>
    /// <returns>The MatchResult if found, null otherwise</returns>
    public async Task<MatchResult?> FindTopMatch(MatchQuery matchQuery)
    {
        var matches = (await FindMatches(matchQuery)).ToList();
        if (!matches.Any())
        {
            return null;
        }

        return matches.MaxBy(match => match.Score);
    }
}
