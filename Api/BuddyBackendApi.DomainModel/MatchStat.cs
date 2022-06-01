namespace BuddyBackendApi.DomainModel;

/// <summary>
/// An anonymized match query that is stored for statistics/data analysis
/// </summary>
public record MatchStat
{
    /// <summary>
    /// Match stat primary ID
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Location of the person that is matched against
    /// </summary>
    public GeoPosition Location { get; init; }

    /// <summary>
    /// Purpose the person is primarily looking for
    /// </summary>
    public Purpose Purpose { get; init; }

    /// <summary>
    /// Matched organization ID
    /// </summary>
    public string? MatchedOrganizationId { get; init; }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="location">Fuzzed location of the person (only pass a fuzzy location here)</param>
    /// <param name="purpose">Purpose the person is looking for</param>
    /// <param name="matchedOrganizationId">Matched organization ID</param>
    public MatchStat(GeoPosition location, Purpose purpose, string? matchedOrganizationId)
    {
        CreatedAt = DateTime.UtcNow;
        Location = location;
        Purpose = purpose;
        MatchedOrganizationId = matchedOrganizationId;
    }
}
