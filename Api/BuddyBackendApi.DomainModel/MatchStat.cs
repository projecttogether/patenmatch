namespace BuddyBackendApi.DomainModel;

/// <summary>
/// An anonymized match query that is stored for statistics/data analysis
/// </summary>
public record MatchStat
{
    /// <summary>
    /// Match stat primary ID
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Last modified date
    /// </summary>
    public DateTime UpdatedAt { get; init; }

    /// <summary>
    /// First name
    /// </summary>
    public string FirstName { get; init; }

    /// <summary>
    /// Surname
    /// </summary>
    public string LastName { get; init; }

    /// <summary>
    /// Email address
    /// </summary>
    public string Email { get; init; }

    /// <summary>
    /// Location of the person that is matched against
    /// </summary>
    public GeoPosition Location { get; init; }

    /// <summary>
    /// Target group the person identifies with
    /// </summary>
    public TargetGroup TargetGroup { get; init; }

    /// <summary>
    /// Language the person speaks
    /// </summary>
    public Language Language { get; init; }

    /// <summary>
    /// Name of the integrating organization
    /// </summary>
    public string IntegrationName { get; init; }

    /// <summary>
    /// Integration url
    /// </summary>
    public string IntegrationUrl { get; init; }

    /// <summary>
    /// Matched organization ID
    /// </summary>
    public Guid? MatchedOrganizationId { get; init; }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="id">Match stat UUID (derived from the match query UUID)</param>
    /// <param name="firstName">First name</param>
    /// <param name="lastName">Last name</param>
    /// <param name="email">Email</param>
    /// <param name="location">Fuzzed location of the person (only pass a fuzzy location here)</param>
    /// <param name="targetGroup">Target group the person identifies with</param>
    /// <param name="language">Language the person speaks</param>
    /// <param name="integrationName">Name of the integrating organization</param>
    /// <param name="integrationUrl">Integration url from the match query</param>
    /// <param name="matchedOrganizationId">Matched organization ID</param>
    public MatchStat(Guid id, string firstName, string lastName, string email, GeoPosition location,
        TargetGroup targetGroup, Language language, string integrationName, string integrationUrl,
        Guid? matchedOrganizationId)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Location = location;
        TargetGroup = targetGroup;
        Language = language;
        IntegrationName = integrationName;
        IntegrationUrl = integrationUrl;
        MatchedOrganizationId = matchedOrganizationId;
    }
}
