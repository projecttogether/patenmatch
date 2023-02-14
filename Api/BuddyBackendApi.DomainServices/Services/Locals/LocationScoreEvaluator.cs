using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Locals;

namespace BuddyBackendApi.DomainServices.Services.Locals;

public class LocationScoreEvaluator : IMatchScoreEvaluator<SearchQuery>
{
    private readonly double _maxDistanceKm;

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="maxDistanceKm">Maximum distance in km that lead to a score other than 1</param>
    public LocationScoreEvaluator(double maxDistanceKm)
    {
        _maxDistanceKm = maxDistanceKm;
    }

    public double Evaluate(SearchQuery searchQuery, Organization organization)
    {
        // Calculate distance and limit it by the max. distance
        var distance = Math.Min(searchQuery.Location.DistanceTo(organization.Location), _maxDistanceKm);

        // Normalize distance to [0.0, 1.0]
        var normDistance = distance / _maxDistanceKm;

        // It's inversely proportional
        return 1.0 - normDistance;
    }
}
