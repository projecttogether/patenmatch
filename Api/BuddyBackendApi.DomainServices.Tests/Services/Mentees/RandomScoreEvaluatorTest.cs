using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Services.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services.Mentees;

public class RandomScoreEvaluatorTest
{
    private static MatchQuery NewMatchQuery()
    {
        // Return any match query (the random score is independent of a match query)
        return OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void ShouldBeARandomValueBetween0And1(int capacity)
    {
        var evaluator = new RandomScoreEvaluator();

        // Do it many times to verify the random-ness for each capacity
        for (var i = 0; i < 10000; ++i)
        {
            var score = evaluator.Evaluate(NewMatchQuery(), OrganizationTestDataBuilder.WithCapacity(capacity));
            Assert.True(score >= 0.0);
            Assert.True(score <= 1.0);
        }
    }

    [Fact]
    public void ShouldWeightHigherCapacitiesMore()
    {
        var evaluator = new RandomScoreEvaluator();

        var sumCapacity4 = 0.0;
        for (var i = 0; i < 10000; ++i)
        {
            sumCapacity4 += evaluator.Evaluate(NewMatchQuery(), OrganizationTestDataBuilder.WithCapacity(4));
        }

        var sumCapacity5 = 0.0;
        for (var i = 0; i < 10000; ++i)
        {
            sumCapacity5 += evaluator.Evaluate(NewMatchQuery(), OrganizationTestDataBuilder.WithCapacity(5));
        }

        Assert.True(sumCapacity4 < sumCapacity5);
    }
}
