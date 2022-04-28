namespace BuddyBackendApi.DomainModel.Score;

/// <summary>
/// Calculates a score based on an organization's capacity
/// </summary>
public class CapacityScoreEvaluator : ISubScoreEvaluator
{
    private readonly int _maxCapacity;

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="maxCapacity">Maximum capacity that leads to a score other than 1.0</param>
    public CapacityScoreEvaluator(int maxCapacity)
    {
        _maxCapacity = maxCapacity;
    }

    public double Evaluate(MatchQuery matchQuery, Organization organization)
    {
        // Limit capacity by the max capacity
        var capacity = Math.Min(organization.Capacity, _maxCapacity);

        // Normalize capacity to [0.0, 1.0]
        var normCapacity = (double)capacity / _maxCapacity;

        // It's fully proportional, so just return the normalized capacity
        return normCapacity;
    }
}
