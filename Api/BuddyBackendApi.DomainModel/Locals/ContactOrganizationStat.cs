namespace BuddyBackendApi.DomainModel.Locals;

/**
 * Contact organization statistics aggregate.
 * Created when a local contacted an organization.
 */
public class ContactOrganizationStat
{
    /// <summary>
    /// Stat ID
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Organization that was contacted
    /// </summary>
    public Guid OrganizationId { get; init; }

    /// <summary>
    /// Location that search was done for
    /// </summary>
    public GeoPosition Location { get; init; }

    /// <summary>
    /// Target groups the query searched for
    /// </summary>
    public IEnumerable<TargetGroup> TargetGroups { get; init; }

    public ContactOrganizationStat(Guid organizationId, GeoPosition location, IEnumerable<TargetGroup> targetGroups)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        OrganizationId = organizationId;
        Location = location;
        TargetGroups = targetGroups;
    }
}
