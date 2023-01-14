namespace BuddyBackendApi.DomainModel.Mentees;

/// <summary>
/// Not-contacted entry grouped per organization. Belongs to the MatchStat aggregate root.
/// </summary>
public class NotContactedEntry
{
    /// <summary>
    /// Match date of the last match
    /// </summary>
    public DateTime LastMatchDate { get; set; }

    /// <summary>
    /// Number of open incidents
    /// </summary>
    public int NumOpen { get; set; }

    /// <summary>
    /// Total number of incidents
    /// </summary>
    public int NumTotal { get; set; }

    /// <summary>
    /// Grouped by organization
    /// </summary>
    public Organization? Organization { get; set; }
}
