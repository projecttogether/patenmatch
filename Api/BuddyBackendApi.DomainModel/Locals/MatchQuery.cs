namespace BuddyBackendApi.DomainModel.Locals;

/// <summary>
/// Locals match query
/// </summary>
public class MatchQuery
{
    /// <summary>
    /// Location of the local
    /// </summary>
    public GeoPosition Location { get; }

    /// <summary>
    /// Addressed target groups
    /// </summary>
    public TargetGroup TargetGroup { get; }

    public MatchQuery(GeoPosition location, TargetGroup targetGroup)
    {
        Location = location;
        TargetGroup = targetGroup;
    }
}
