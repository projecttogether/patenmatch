using System.Collections.Generic;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Services.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services.Mentees;

public class LocationScoreEvaluatorTest
{
    private static Organization NewOrganization(GeoPosition location)
    {
        var organization = OrganizationTestDataBuilder.Any();
        organization.ChangeLocation(location, "00000", 50);
        return organization;
    }

    private static MatchQuery NewMatchQuery(GeoPosition location)
    {
        return new MatchQuery("Max", "Mustermann", "test@example.com", location, "23564",
            TargetGroup.Families, Language.English, "tests", "http://test.tld");
    }

    [Theory]
    [InlineData(0, 0, 10, 10)]
    [InlineData(-10, -10, 10, 10)]
    [InlineData(-10, -10, 100, 100)]
    [InlineData(-100, -100, 300, 300)]
    public void ShouldEvaluateBetweenZeroAndOne(double lat1, double lon1, double lat2, double lon2)
    {
        var evaluator = new LocationScoreEvaluator(100);
        var score = evaluator.Evaluate(NewMatchQuery(new GeoPosition(lat1, lon1)),
            NewOrganization(new GeoPosition(lat2, lon2)));

        Assert.True(score >= 0.0);
        Assert.True(score <= 1.0);
    }

    [Fact]
    public void ShouldEvaluateZeroForVeryHighDistance()
    {
        var evaluator = new LocationScoreEvaluator(100);
        var score = evaluator.Evaluate(NewMatchQuery(new GeoPosition(10, 10)),
            NewOrganization(new GeoPosition(200, 200)));

        Assert.Equal(0.0, score);
    }

    [Fact]
    public void ShouldEvaluateHigherScoreForLowerDistance()
    {
        var evaluator = new LocationScoreEvaluator(1000);
        var scoreHigh = evaluator.Evaluate(NewMatchQuery(new GeoPosition(20, 20)),
            NewOrganization(new GeoPosition(21, 21)));
        var scoreLow = evaluator.Evaluate(NewMatchQuery(new GeoPosition(10, 10)),
            NewOrganization(new GeoPosition(22, 22)));

        Assert.True(scoreHigh > scoreLow);
    }
}
