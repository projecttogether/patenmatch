namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Represents a organization that provides buddy services
/// </summary>
public class Organization
{
    public Organization(int id, string name, string eMail, ICollection<Purpose> providedPurposes, GeoPosition location)
    {
        Id = id;
        Name = name;
        EMail = eMail;
        ProvidedPurposes = providedPurposes;
        Location = location;
    }

    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Organization name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// E-Mail address the organization can be reached at
    /// </summary>
    public string EMail { get; set; }

    /// <summary>
    /// Purposes the organization provides
    /// </summary>
    public ICollection<Purpose> ProvidedPurposes { get; set; }

    /// <summary>
    /// Location the organization is located at
    /// </summary>
    public GeoPosition Location { get; set; }
}
