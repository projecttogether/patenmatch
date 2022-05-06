using System.Collections.Generic;
using BuddyBackendApi.DomainModel.Score;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests.Score;

public class LocationScoreEvaluatorTest
{
    private static Organization NewOrganization(GeoPosition location)
    {
        return new Organization("Test", "test@example.com",
            new List<Purpose>(), location, 50, 100);
    }

    private static MatchQuery NewMatchQuery(GeoPosition location)
    {
        return new MatchQuery("Max", "Mustermann", "test@example.com", location, Purpose.Families);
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

    [Fact]
    public void ShouldCalculateRoughlyCorrectDistance()
    {
        // This data is taken from Google Maps
        var pos1 = new GeoPosition(53.86932838936516, 10.684552379094084);
        var pos2 = new GeoPosition(53.55315528326464, 9.995160309548682);
        double expectedDistance = 57980;

        double allowedError = 2.0; // needed because of not precise measurements in Google Maps
        double actualDistance = LocationScoreEvaluator.DistanceBetweenTwoGeoPositions(pos1, pos2);
        Assert.True(actualDistance - expectedDistance <= allowedError);
    }
}
