using System.Collections.Generic;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.Mentees;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services;

public class OverallScoreEvaluatorTest
{
    private static Organization NewOrganization()
    {
        var organization = new Organization(true, true, "Test", "test@example.com",
            "", new List<TargetGroup>(), 2, "");
        organization.ChangeLocation(new GeoPosition(0, 0), "00000", 50);
        return organization;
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
        var scoreEvaluatorLow = new MatchScoreEvaluatorService<MatchQuery>();
        scoreEvaluatorLow.AddEvaluator(new CapacityScoreEvaluator(), 2);
        var scoreLow = scoreEvaluatorLow.Evaluate(NewMatchQuery(), NewOrganization());

        var scoreEvaluatorHigh = new MatchScoreEvaluatorService<MatchQuery>();
        scoreEvaluatorHigh.AddEvaluator(new CapacityScoreEvaluator(), 3);
        var scoreHigh = scoreEvaluatorHigh.Evaluate(NewMatchQuery(), NewOrganization());

        Assert.True(scoreHigh > scoreLow);
    }

    [Fact]
    public void ShouldHaveGreaterScoreForTwoEvaluators()
    {
        var scoreEvaluator = new MatchScoreEvaluatorService<MatchQuery>();
        scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 2);
        var scoreLow = scoreEvaluator.Evaluate(NewMatchQuery(), NewOrganization());

        scoreEvaluator.AddEvaluator(new CapacityScoreEvaluator(), 1);
        var scoreHigh = scoreEvaluator.Evaluate(NewMatchQuery(), NewOrganization());

        Assert.True(scoreHigh > scoreLow);
    }
}
