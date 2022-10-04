using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services.ScoreEvaluators;

/// <summary>
/// Calculates a score based on an organization's capacity
/// </summary>
public class CapacityScoreEvaluator : ISubScoreEvaluator
{
    /// <summary>
    /// Lower capacity interval bound
    /// </summary>
    private const int MinCapacity = 1;

    /// <summary>
    /// Upper capacity interval bound
    /// </summary>
    private const int MaxCapacity = 5;

    /// <summary>
    /// Constructor
    /// </summary>
    public CapacityScoreEvaluator()
    {
    }

    public double Evaluate(MatchQuery matchQuery, Organization organization)
    {
        if (organization.Capacity is < MinCapacity or > MaxCapacity)
            throw new ArgumentException();

        var intervalLength = MaxCapacity - MinCapacity;

        // Normalize interval [MinCapacity,MaxCapacity] to [0.0, 1.0]
        var normCapacity = (double)(organization.Capacity - MinCapacity) / intervalLength;

        // It's fully proportional, so just return the normalized capacity
        return normCapacity;
    }
}
