namespace BuddyBackendApi.DomainModel.Locals;

/// <summary>
/// Locals match query
/// </summary>
public class SearchQuery
{
    /// <summary>
    /// Location of the local
    /// </summary>
    public GeoPosition Location { get; }

    /// <summary>
    /// Addressed target groups
    /// </summary>
    public IEnumerable<TargetGroup> TargetGroups { get; }

    public SearchQuery(GeoPosition location, IEnumerable<TargetGroup> targetGroups)
    {
        Location = location;
        TargetGroups = targetGroups;
    }
}
