namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Represents a organization that provides buddy services
/// </summary>
public class Organization
{
    /// <summary>
    /// A globally active organization is defined by its location at (0,0) at a high distance
    /// </summary>
    private static readonly GeoPosition GlobalOrganizationLocation = new GeoPosition(0, 0);
    private static readonly string GlobalOrganizationAddress = "n/a";
    private static readonly double GlobalOrganizationMaxDistance = 1000000;

    /// <summary>
    /// Constructs a local organization
    /// </summary>
    /// <param name="enabledNewcomer"></param>
    /// <param name="enabledLocals"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="websiteUrl"></param>
    /// <param name="targetGroups"></param>
    /// <param name="location"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <param name="infoText"></param>
    public Organization(bool enabledNewcomer, bool enabledLocals, string name, string email, string websiteUrl,
        ICollection<TargetGroup> targetGroups, GeoPosition location, string address, double maxDistanceKm, int capacity,
        string infoText)
    {
        Id = Guid.NewGuid();
        EnabledNewcomer = enabledNewcomer;
        EnabledLocals = enabledLocals;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Email = email;
        WebsiteUrl = websiteUrl;
        TargetGroups = targetGroups;
        Location = location;
        Address = address;
        MaxDistanceKm = maxDistanceKm;
        Capacity = capacity;
        InfoText = infoText;
    }

    /**
     * Constructs a global organization
     */
    public Organization(bool enabledNewcomer, bool enabledLocals, string name, string email, string websiteUrl,
        ICollection<TargetGroup> targetGroups, int capacity, string infoText)
    {
        Id = Guid.NewGuid();
        EnabledNewcomer = enabledNewcomer;
        EnabledLocals = enabledLocals;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Email = email;
        WebsiteUrl = websiteUrl;
        TargetGroups = targetGroups;
        Location = GlobalOrganizationLocation;
        Address = GlobalOrganizationAddress;
        MaxDistanceKm = GlobalOrganizationMaxDistance;
        Capacity = capacity;
        InfoText = infoText;
    }

    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Whether the organization is enabled for newcomer matching
    /// </summary>
    public bool EnabledNewcomer { get; set; }

    /// <summary>
    /// Whether the organization is enabled for locals matching
    /// </summary>
    public bool EnabledLocals { get; set; }

    /// <summary>
    /// Organization name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// E-Mail address the organization can be reached at
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Website URL of the organization
    /// </summary>
    public string WebsiteUrl { get; set; }

    /// <summary>
    /// Target groups the organization provides
    /// </summary>
    public ICollection<TargetGroup> TargetGroups { get; set; }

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
    public int Capacity { get; set; }

    /// <summary>
    /// Text that describes the url (especially shown on the locals matching page)
    /// </summary>
    public string InfoText { get; set; }

    /// <summary>
    /// Checks whether an organization is globally active
    /// </summary>
    /// <returns>true if globally active, false otherwise</returns>
    public bool IsGlobal()
    {
        return Location.Equals(GlobalOrganizationLocation)
               && Address == GlobalOrganizationAddress;
    }

    /// <summary>
    /// Sets location and address to the global address/location
    /// </summary>
    public void MakeGlobal()
    {
        Location = GlobalOrganizationLocation;
        Address = GlobalOrganizationAddress;
        MaxDistanceKm = GlobalOrganizationMaxDistance;
    }
}
