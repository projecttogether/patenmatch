using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;

namespace BuddyBackendApi.ApplicationServices.Services.Locals;

public record MatchResult(Organization Organization, double Score, string? LogoUrl);

/// <summary>
/// Locals match services that matches locals against organizations
/// </summary>
public class MatchService
{
    private readonly IGeoResolveService _geoResolveService;
    private readonly MatchScoreEvaluatorService<SearchQuery> _localsMatchScoreEvaluatorService;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly OrganizationService _organizationService;

    public MatchService(IGeoResolveService geoResolveService,
        MatchScoreEvaluatorService<SearchQuery> localsMatchScoreEvaluatorService,
        IOrganizationRepository organizationRepository,
        OrganizationService organizationService)
    {
        _geoResolveService = geoResolveService;
        _localsMatchScoreEvaluatorService = localsMatchScoreEvaluatorService;
        _organizationRepository = organizationRepository;
        _organizationService = organizationService;
    }

    /// <summary>
    /// Finds matches for locals against organizations
    /// </summary>
    /// <param name="zipCode">Zip code the local is located in</param>
    /// <param name="targetGroup">Target group that is searched for</param>
    /// <returns>List of match results (tuple of organization and match score)</returns>
    public async Task<IEnumerable<MatchResult>> FindMatches(int zipCode, TargetGroup targetGroup)
    {
        var location = await _geoResolveService.ResolveAddress(zipCode.ToString());

        // Filter by mandatory criteria
        var organizations = await _organizationRepository.FindByMandatoryCriteria(
            null, true, location, targetGroup);

        // Sort by their match score
        var matchQuery = new SearchQuery(location, targetGroup);
        var matchResults = organizations
            .Select(organization =>
                new MatchResult(organization,
                    _localsMatchScoreEvaluatorService.Evaluate(matchQuery, organization),
                    _organizationService.GetOrganizationLogo(organization)))
            .OrderByDescending(matchResult => matchResult.Score);

        return matchResults;
    }
}
