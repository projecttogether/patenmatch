using System.Collections.Generic;
using BuddyBackendApi.DomainModel.Score;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests.Score;

public class OverallScoreEvaluatorTest
{
    private static Organization NewOrganization()
    {
        return new Organization(true, "Test", "test@example.com",
            new List<TargetGroup>(), new GeoPosition(0, 0), "00000",
            50, 2);
    }

    private static MatchQuery NewMatchQuery()
    {
        return new MatchQuery("Max", "Mustermann", "test@example.com",
            new GeoPosition(0 ,0), "23564",
            TargetGroup.Families, Language.English, "tests", "http://test.tld");
    }

    [Fact]
    public void ShouldHaveGreaterScoreForGreaterWeight()
    {
        var scoreEvaluatorLow = new OverallScoreEvaluator();
        scoreEvaluatorLow.AddEvaluator(new CapacityScoreEvaluator(), 2);
        var scoreLow = scoreEvaluatorLow.Evaluate(NewMatchQuery(), NewOrganization());

        var scoreEvaluatorHigh = new OverallScoreEvaluator();
        scoreEvaluatorHigh.AddEvaluator(new CapacityScoreEvaluator(), 3);
        var scoreHigh = scoreEvaluatorHigh.Evaluate(NewMatchQuery(), NewOrganization());

        Assert.True(scoreHigh > scoreLow);
    }

    [Fact]
    public void ShouldHaveGreaterScoreForTwoEvaluators()
    {
        var scoreEvaluator = new OverallScoreEvaluator();
        scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 2);
        var scoreLow = scoreEvaluator.Evaluate(NewMatchQuery(), NewOrganization());

        scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 1);
        var scoreHigh = scoreEvaluator.Evaluate(NewMatchQuery(), NewOrganization());

        Assert.True(scoreHigh > scoreLow);
    }
}
