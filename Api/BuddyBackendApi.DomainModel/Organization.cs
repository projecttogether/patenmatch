namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Represents a organization that provides buddy services
/// </summary>
public class Organization
{
    public Organization(string name, string email, ICollection<Purpose> providedPurposes, GeoPosition location,
        int capacity)
    {
        Name = name;
        Email = email;
        ProvidedPurposes = providedPurposes;
        Location = location;
        Capacity = capacity;
    }

    /// <summary>
    /// Unique identifier
    /// </summary>
    public string? Id { get; set; }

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
    /// Capacity available yet
    /// </summary>
    public int Capacity { get; set; } = 0;
}
