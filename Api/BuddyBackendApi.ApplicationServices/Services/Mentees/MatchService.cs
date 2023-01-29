using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.ApplicationServices.Services.Mentees;

/// <summary>
/// A match result pair
/// </summary>
/// <param name="Organization">Matched organization</param>
/// <param name="Score">Score calculated for the Organization</param>
public record MatchResult(Organization Organization, double Score);

/// <summary>
/// Matches mentees against the organization database
/// </summary>
public class MatchService
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly MatchScoreEvaluatorService<MatchQuery> _matchScoreEvaluator;

    public MatchService(IOrganizationRepository organizationRepository, MatchScoreEvaluatorService<MatchQuery> matchScoreEvaluator)
    {
        _organizationRepository = organizationRepository;
        _matchScoreEvaluator = matchScoreEvaluator;
    }

    /// <summary>
    /// Finds all suitable matches for a given query
    /// that fulfill the mandatory criteria
    /// </summary>
    /// <param name="matchQuery">Match query</param>
    /// <returns>An enumerable of matches</returns>
    public async Task<IEnumerable<MatchResult>> FindMatches(MatchQuery matchQuery)
    {
        var organizations = await _organizationRepository.FindByMandatoryCriteria(
            true, null, matchQuery.Location,
            new List<TargetGroup>() { matchQuery.TargetGroup });

        return organizations.Select(organization =>
        {
            var score = _matchScoreEvaluator.Evaluate(matchQuery, organization);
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
