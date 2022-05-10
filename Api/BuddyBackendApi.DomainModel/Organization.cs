namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Represents a organization that provides buddy services
/// </summary>
public class Organization
{
    public Organization(string name, string email, ICollection<Purpose> providedPurposes, GeoPosition location,
        string address, double maxDistanceKm, int capacity)
    {
        Name = name;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Email = email;
        ProvidedPurposes = providedPurposes;
        Location = location;
        Address = address;
        MaxDistanceKm = maxDistanceKm;
        Capacity = capacity;
    }

    /// <summary>
    /// Unique identifier
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Organization name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// E-Mail address the organization can be reached at
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Purposes the organization provides
    /// </summary>
    public ICollection<Purpose> ProvidedPurposes { get; set; }

    /// <summary>
    /// Location the organization is located at
    /// </summary>
    public GeoPosition Location { get; set; }

    /// <summary>
    /// Human-readable address (only for reference)
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// Maximum distance in kilo metres that the organization is available for
    /// </summary>
    public double MaxDistanceKm { get; set; }

    /// <summary>
    /// Capacity available yet
    /// </summary>
    public int Capacity { get; set; } = 0;
}
