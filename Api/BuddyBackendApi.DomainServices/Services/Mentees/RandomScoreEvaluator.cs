using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;

namespace BuddyBackendApi.DomainServices.Services.Mentees;

/// <summary>
/// A random subscore that generates a normalized value and is additionally weighted by the organization's capacity.
/// That means that organizations with a higher capacity also generate a higher random score.
/// </summary>
public class RandomScoreEvaluator : IMatchScoreEvaluator<MatchQuery>
{
    public double Evaluate(MatchQuery matchQuery, Organization organization)
    {
        // This is different from the normalization we do in capacity score evaluator.
        // We do not want zero values here (because then this function will also always return 0 for capacity = 1.
        // Therefore, we distribute the capacity score into one more piece
        const int intervalLength = CapacityScoreEvaluator.MaxCapacity - CapacityScoreEvaluator.MinCapacity + 1;
        var normalizedCapacity = (double)organization.Capacity / intervalLength;

        var randomGenerator = new Random();
        var random = randomGenerator.NextDouble();

        return normalizedCapacity * random;
    }
}
