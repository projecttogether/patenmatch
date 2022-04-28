namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Geographical earth position
/// </summary>
public class GeoPosition
{
    /// <summary>
    /// Latitude coordinate
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Longitude coordinate
    /// </summary>
    public double Longitude { get; set; }

    public GeoPosition(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
}
