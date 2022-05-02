using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.DomainServices.Services;

public record MatchResult(Organization Organization, double Score);

public class MatchService
{
    private IOrganizationRepository _organizationRepository;
    private OverallScoreEvaluator _scoreEvaluator;

    public MatchService(IOrganizationRepository organizationRepository, OverallScoreEvaluator scoreEvaluator)
    {
        _organizationRepository = organizationRepository;
        _scoreEvaluator = scoreEvaluator;
    }

    public async Task<IEnumerable<MatchResult>> FindMatches(MatchQuery matchQuery)
    {
        var organizations = await _organizationRepository.FindAll();
        return organizations.Select(organization =>
        {
            var score = _scoreEvaluator.Evaluate(matchQuery, organization);
            return new MatchResult(organization, score);
        });
    }
}
