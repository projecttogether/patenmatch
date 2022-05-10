using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services;

/// <summary>
/// Resolves addresses into geo coordinates
/// </summary>
public interface IGeoResolveService
{
    /// <summary>
    /// Resolves a postal code (PLZ)
    /// </summary>
    /// <param name="plz">Postal code (PLZ)</param>
    /// <returns>Geo coordinates of the geographical middle</returns>
    Task<GeoPosition> ResolvePlz(int plz);
}

// TODO: Remove once there's a working implementation
public class StubGeoResolveService : IGeoResolveService
{
    public Task<GeoPosition> ResolvePlz(int plz)
    {
        return Task.FromResult(new GeoPosition(0, 0));
    }
}
