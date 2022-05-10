using System;
using System.Threading.Tasks;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.Infrastructure.GeoPlzDB.Services;
using Xunit;

namespace BuddyBackendApi.Infrastructure.GeoPlzDB.Tests;

public class PlzGeoResolveServiceTest
{
    [Fact]
    public async Task ShouldFindCorrectCoordinatesForPlz()
    {
        var plzGeoResolveService = new PlzGeoResolveService();
        var position = await plzGeoResolveService.ResolveAddress("23564");
        Assert.Equal(53.86, position.Latitude, 1);
        Assert.Equal(10.73, position.Longitude, 1);
    }

    [Fact]
    public async Task ShouldThrowInvalidAddressExceptionForInvalidPlzFormat()
    {
        var plzGeoResolveService = new PlzGeoResolveService();
        await Assert.ThrowsAsync<InvalidPostalAddressException>(() => plzGeoResolveService.ResolveAddress("invalid"));
    }

    [Fact]
    public async Task ShouldThrowInvalidAddressExceptionForUnknownPlz()
    {
        var plzGeoResolveService = new PlzGeoResolveService();
        await Assert.ThrowsAsync<InvalidPostalAddressException>(() => plzGeoResolveService.ResolveAddress("00000"));
    }
}
