namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Represents a match query that was typed
/// into the system by a refugee
/// </summary>
public record MatchQuery
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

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
    /// Postal address belonging to the geo coords above
    /// </summary>
    public string PostalAddress { get; init; }

    /// <summary>
    /// Target groups the person identifies with
    /// </summary>
    public TargetGroup TargetGroup { get; init; }

    /// <summary>
    /// Language the person speaks (e.g. used in mails)
    /// </summary>
    public Language Language { get; init; }

    /// <summary>
    /// Name of the integrating organization
    /// </summary>
    public string IntegrationName { get; init; }

    /// <summary>
    /// URL of the integration portal
    /// </summary>
    public string IntegrationUrl { get; init; }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="firstName">First name</param>
    /// <param name="lastName">Surname</param>
    /// <param name="email">Email address</param>
    /// <param name="location">Location of the person</param>
    /// <param name="postalAddress">Postal address</param>
    /// <param name="targetGroup">Target group identifies with</param>
    /// <param name="language">Language e.g. used in mails</param>
    /// <param name="integrationName">Name of the integrating organization</param>
    /// <param name="integrationUrl">Integration url</param>
    public MatchQuery(string firstName, string lastName, string email, GeoPosition location, string postalAddress,
        TargetGroup targetGroup, Language language, string integrationName, string integrationUrl)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Location = location;
        PostalAddress = postalAddress;
        TargetGroup = targetGroup;
        Language = language;
        IntegrationName = integrationName;
        IntegrationUrl = integrationUrl;
    }
}
