using System;
using System.Collections.Generic;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services.ScoreEvaluators;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services.ScoreEvaluators;

public class CapacityScoreEvaluatorTest
{
    private static Organization NewOrganization(int capacity)
    {
        return new Organization(true, "Test", "test@example.com",
            new List<TargetGroup>(), new GeoPosition(0, 0), "00000",
            50, capacity);
    }

    private static MatchQuery NewMatchQuery()
    {
        return new MatchQuery("Max", "Mustermann", "test@example.com",
            new GeoPosition(0, 0), "23564", TargetGroup.Families, Language.English,
            "tests", "http://test.tld");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    public void ShouldEvaluateBetweenZeroAndOne(int capacity)
    {
        var evaluator = new CapacityScoreEvaluator();
        var score = evaluator.Evaluate(NewMatchQuery(), NewOrganization(capacity));

        Assert.True(score >= 0.0);
        Assert.True(score <= 1.0);
    }

    [Fact]
    public void ShouldEvaluateHigherScoreForHigherCapacity()
    {
        var evaluator = new CapacityScoreEvaluator();
        var scoreLow = evaluator.Evaluate(NewMatchQuery(), NewOrganization(1));
        var scoreHigh = evaluator.Evaluate(NewMatchQuery(), NewOrganization(2));

        Assert.True(scoreHigh > scoreLow);
    }

    [Fact]
    public void ShouldThrowForInvalidCapacity()
    {
        var evaluator = new CapacityScoreEvaluator();

        Assert.Throws<ArgumentException>(() => evaluator.Evaluate(NewMatchQuery(), NewOrganization(10)));
    }
}
