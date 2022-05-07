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

    /// <summary>
    /// Calculates the distance between two points
    /// </summary>
    /// <param name="other">The other point</param>
    /// <returns>Distance in kilometres</returns>
    public double DistanceTo(GeoPosition other)
    {
        // See https://www.movable-type.co.uk/scripts/latlong.html
        var R = 6371e3; // metres
        var φ1 = this.Latitude * Math.PI/180; // φ, λ in radians
        var φ2 = other.Latitude * Math.PI/180;
        var Δφ = (other.Latitude-this.Latitude) * Math.PI/180;
        var Δλ = (other.Longitude-this.Longitude) * Math.PI/180;

        var a = Math.Sin(Δφ/2) * Math.Sin(Δφ/2) +
                Math.Cos(φ1) * Math.Cos(φ2) *
                Math.Sin(Δλ/2) * Math.Sin(Δλ/2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1-a));

        var d = R * c; // in metres
        return d / 1000.0;
    }
}
