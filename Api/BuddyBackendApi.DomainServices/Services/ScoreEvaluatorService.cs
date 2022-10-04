using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services.ScoreEvaluators;

namespace BuddyBackendApi.DomainServices.Services;

public class ScoreEvaluatorService
{
    private record EvaluatorItem(ISubScoreEvaluator Evaluator, double Weight);

    private readonly ICollection<EvaluatorItem> _evaluators = new List<EvaluatorItem>();

    public void AddEvaluator(ISubScoreEvaluator evaluator, double weight)
    {
        _evaluators.Add(new EvaluatorItem(evaluator, weight));
    }

    public double Evaluate(MatchQuery matchQuery, Organization organization)
    {
        return _evaluators.Aggregate(0.0, (sum, item) =>
            sum + item.Evaluator.Evaluate(matchQuery, organization) * item.Weight);
    }
}
