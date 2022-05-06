using System.Collections.Generic;
using BuddyBackendApi.DomainModel.Score;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests.Score;

public class CapacityScoreEvaluatorTest
{
    private static Organization NewOrganization(int capacity)
    {
        return new Organization("Test", "test@example.com",
            new List<Purpose>(), new GeoPosition(0, 0), 50, capacity);
    }

    private static MatchQuery NewMatchQuery()
    {
        return new MatchQuery("Max", "Mustermann", "test@example.com",
            new GeoPosition(0, 0), Purpose.Families);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(100, 100)]
    [InlineData(200, 100)]
    [InlineData(10, 10)]
    public void ShouldEvaluateBetweenZeroAndOne(int capacity, int maxCapacity)
    {
        var evaluator = new CapacityScoreEvaluator(maxCapacity);
        var score = evaluator.Evaluate(NewMatchQuery(), NewOrganization(capacity));

        Assert.True(score >= 0.0);
        Assert.True(score <= 1.0);
    }

    [Fact]
    public void ShouldEvaluateHigherScoreForHigherCapacity()
    {
        var evaluator = new CapacityScoreEvaluator(100);
        var scoreLow = evaluator.Evaluate(NewMatchQuery(), NewOrganization(10));
        var scoreHigh = evaluator.Evaluate(NewMatchQuery(), NewOrganization(20));

        Assert.True(scoreHigh > scoreLow);
    }

    [Fact]
    public void ShouldReturnSameScoreIfHigherThanMaxCapacity()
    {
        var evaluator = new CapacityScoreEvaluator(50);
        var scoreLow = evaluator.Evaluate(NewMatchQuery(), NewOrganization(50));
        var scoreHigh = evaluator.Evaluate(NewMatchQuery(), NewOrganization(80));

        Assert.Equal(scoreHigh, scoreLow);
    }
}
