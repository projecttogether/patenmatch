using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services;

public class MatchScoreEvaluatorService<T>
{
    private record EvaluatorItem(IMatchScoreEvaluator<T> Evaluator, double Weight);

    private readonly ICollection<EvaluatorItem> _evaluators = new List<EvaluatorItem>();

    public void AddEvaluator(IMatchScoreEvaluator<T> evaluator, double weight)
    {
        _evaluators.Add(new EvaluatorItem(evaluator, weight));
    }

    public double Evaluate(T matchQuery, Organization organization)
    {
        return _evaluators.Aggregate(0.0, (sum, item) =>
            sum + item.Evaluator.Evaluate(matchQuery, organization) * item.Weight);
    }
}
