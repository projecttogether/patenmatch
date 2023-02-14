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

    private const string GlobalOrganizationAddress = "n/a";
    private const double GlobalOrganizationMaxDistance = 1000000;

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
    public DateTime CreatedAt { get; private set; }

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
    public GeoPosition Location { get; private set; }

    /// <summary>
    /// Human-readable address (only for reference)
    /// </summary>
    public string Address { get; private set; }

    /// <summary>
    /// Maximum distance in kilo metres that the organization is available for
    /// </summary>
    public double MaxDistanceKm { get; private set; }

    /// <summary>
    /// Capacity available yet
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Text that describes the url (especially shown on the locals matching page)
    /// </summary>
    public string InfoText { get; set; }

    /// <summary>
    /// Whether the organization has a logo uploaded
    /// </summary>
    public bool HasLogo { get; set; } = false;

    /// <summary>
    /// Relocates the organization
    /// </summary>
    /// <param name="location">New location</param>
    /// <param name="address">New human-friendly address</param>
    /// <param name="maxDistanceKm">New max distance in kilometers</param>
    public void ChangeLocation(GeoPosition location, string address, double maxDistanceKm)
    {
        Location = location;
        Address = address;
        MaxDistanceKm = maxDistanceKm;
    }

    /// <summary>
    /// Changes its location in a way that it gets a global organization
    /// </summary>
    public void ChangeLocationToGlobal()
    {
        Location = GlobalOrganizationLocation;
        Address = GlobalOrganizationAddress;
        MaxDistanceKm = GlobalOrganizationMaxDistance;
    }

    /// <summary>
    /// Checks whether an organization is globally active
    /// </summary>
    /// <returns>true if globally active, false otherwise</returns>
    public bool IsGlobal()
    {
        return Location.Equals(GlobalOrganizationLocation)
               && Address == GlobalOrganizationAddress;
    }
}
