using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services.ScoreEvaluators;

/// <summary>
/// A sub-score evaluator that is combined by the OverallScoreEvaluator
/// </summary>
public interface ISubScoreEvaluator
{
    /// <summary>
    /// Calculates a score for the given MatchQuery and Organization
    /// </summary>
    /// <param name="matchQuery">MatchQuery you want to calculate against</param>
    /// <param name="organization">Organization you want to calculate against</param>
    /// <returns>A normalized score in the interval [0.0, 1.0]</returns>
    double Evaluate(MatchQuery matchQuery, Organization organization);
}
