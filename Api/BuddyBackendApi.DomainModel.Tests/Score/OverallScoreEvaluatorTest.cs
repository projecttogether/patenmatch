using System.Collections.Generic;
using BuddyBackendApi.DomainModel.Score;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests.Score;

public class OverallScoreEvaluatorTest
{
    private static Organization NewOrganization()
    {
        return new Organization("Test", "test@example.com",
            new List<Purpose>(), new GeoPosition(0, 0),
            50, 100);
    }

    private static MatchQuery NewMatchQuery()
    {
        return new MatchQuery("Max", "Mustermann", "test@example.com",
            new GeoPosition(0 ,0), Purpose.Families);
    }

    [Fact]
    public void ShouldHaveGreaterScoreForGreaterWeight()
    {
        var scoreEvaluatorLow = new OverallScoreEvaluator();
        scoreEvaluatorLow.AddEvaluator(new CapacityScoreEvaluator(100), 2);
        var scoreLow = scoreEvaluatorLow.Evaluate(NewMatchQuery(), NewOrganization());

        var scoreEvaluatorHigh = new OverallScoreEvaluator();
        scoreEvaluatorHigh.AddEvaluator(new CapacityScoreEvaluator(100), 3);
        var scoreHigh = scoreEvaluatorHigh.Evaluate(NewMatchQuery(), NewOrganization());

        Assert.True(scoreHigh > scoreLow);
    }

    [Fact]
    public void ShouldHaveGreaterScoreForTwoEvaluators()
    {
        var scoreEvaluator = new OverallScoreEvaluator();
        scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(100), 2);
        var scoreLow = scoreEvaluator.Evaluate(NewMatchQuery(), NewOrganization());

        scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(100), 1);
        var scoreHigh = scoreEvaluator.Evaluate(NewMatchQuery(), NewOrganization());

        Assert.True(scoreHigh > scoreLow);
    }
}
