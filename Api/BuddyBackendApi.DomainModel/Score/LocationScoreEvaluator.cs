namespace BuddyBackendApi.DomainModel.Score;

/// <summary>
/// A score evaluator that calculates a score based on the geo location
/// </summary>
public class LocationScoreEvaluator : ISubScoreEvaluator
{
    private double _maxDistanceKm;

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="maxDistanceKm">Maximum distance in km that lead to a score other than 1</param>
    public LocationScoreEvaluator(double maxDistanceKm)
    {
        _maxDistanceKm = maxDistanceKm;
    }

    public double Evaluate(MatchQuery matchQuery, Organization organization)
    {
        // Calculate distance and limit it by the max. distance
        var distance = Math.Min(DistanceBetweenTwoGeoPositions(matchQuery.Location, organization.Location),
            _maxDistanceKm);

        // Normalize distance to [0.0, 1.0]
        var normDistance = distance / _maxDistanceKm;

        // It's inversely proportional
        return 1.0 - normDistance;
    }

    public static double DistanceBetweenTwoGeoPositions(GeoPosition pos1, GeoPosition pos2)
    {
        // See https://www.movable-type.co.uk/scripts/latlong.html
        var R = 6371e3; // metres
        var φ1 = pos1.Latitude * Math.PI/180; // φ, λ in radians
        var φ2 = pos2.Latitude * Math.PI/180;
        var Δφ = (pos2.Latitude-pos1.Latitude) * Math.PI/180;
        var Δλ = (pos2.Longitude-pos1.Longitude) * Math.PI/180;

        var a = Math.Sin(Δφ/2) * Math.Sin(Δφ/2) +
            Math.Cos(φ1) * Math.Cos(φ2) *
            Math.Sin(Δλ/2) * Math.Sin(Δλ/2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1-a));

        var d = R * c; // in metres
        return d / 1000.0;
    }
}
