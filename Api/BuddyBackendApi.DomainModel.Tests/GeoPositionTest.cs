using BuddyBackendApi.DomainModel.Score;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

public class GeoPositionTest
{
    [Fact]
    public void ShouldCalculateRoughlyCorrectDistance()
    {
        // This data is taken from Google Maps
        var pos1 = new GeoPosition(53.86932838936516, 10.684552379094084);
        var pos2 = new GeoPosition(53.55315528326464, 9.995160309548682);
        double expectedDistance = 57980;

        double allowedError = 2.0; // needed because of not precise measurements in Google Maps
        double actualDistance = pos1.DistanceTo(pos2);
        Assert.True(actualDistance - expectedDistance <= allowedError);
    }
}
