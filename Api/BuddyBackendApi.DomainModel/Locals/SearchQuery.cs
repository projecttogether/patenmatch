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
    public TargetGroup TargetGroup { get; }

    public SearchQuery(GeoPosition location, TargetGroup targetGroup)
    {
        Location = location;
        TargetGroup = targetGroup;
    }
}
