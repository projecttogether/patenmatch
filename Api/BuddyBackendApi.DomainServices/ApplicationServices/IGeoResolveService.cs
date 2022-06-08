using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.ApplicationServices;

public class InvalidPostalAddressException : Exception
{
}

/// <summary>
/// Resolves addresses into geo coordinates
/// </summary>
public interface IGeoResolveService
{
    /// <summary>
    /// Resolves an address into geo coordinates
    /// </summary>
    /// <param name="address">Address in a format that is understood by the specific geo resolve service</param>
    /// <returns>Geo coordinates of the geographical middle</returns>
    /// <exception cref="InvalidPostalAddressException">If the passed address was invalid in some way</exception>
    Task<GeoPosition> ResolveAddress(string address);
}

// TODO: Remove once there's a working implementation
public class StubGeoResolveService : IGeoResolveService
{
    public Task<GeoPosition> ResolveAddress(string address)
    {
        return Task.FromResult(new GeoPosition(0, 0));
    }
}
