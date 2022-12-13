using System;
using System.Collections.Generic;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services.ScoreEvaluators;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services.ScoreEvaluators;

public class CapacityScoreEvaluatorTest
{
    private static MatchQuery NewMatchQuery()
    {
        // Return any match query (the capacity score is independent of a match query)
        return OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    public void ShouldEvaluateBetweenZeroAndOne(int capacity)
    {
        var evaluator = new CapacityScoreEvaluator();
        var score = evaluator.Evaluate(NewMatchQuery(), OrganizationTestDataBuilder.WithCapacity(capacity));

        Assert.True(score >= 0.0);
        Assert.True(score <= 1.0);
    }

    [Fact]
    public void ShouldEvaluateHigherScoreForHigherCapacity()
    {
        var evaluator = new CapacityScoreEvaluator();
        var scoreLow = evaluator.Evaluate(NewMatchQuery(), OrganizationTestDataBuilder.WithCapacity(1));
        var scoreHigh = evaluator.Evaluate(NewMatchQuery(), OrganizationTestDataBuilder.WithCapacity(2));

        Assert.True(scoreHigh > scoreLow);
    }

    [Fact]
    public void ShouldThrowForInvalidCapacity()
    {
        var evaluator = new CapacityScoreEvaluator();

        Assert.Throws<ArgumentException>(() => evaluator.Evaluate(NewMatchQuery(),
            OrganizationTestDataBuilder.WithCapacity(10)));
    }
}
