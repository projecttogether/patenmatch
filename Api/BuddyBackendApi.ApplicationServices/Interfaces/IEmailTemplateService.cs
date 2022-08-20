using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.ApplicationServices.Interfaces;

public record FormattedEmail(string Subject, string HtmlContent, string TextContent);

/// <summary>
/// Provides email sending services
/// </summary>
public interface IEmailTemplateService
{
    /// <summary>
    /// Sends a match query confirmation email to a user with a token
    /// </summary>
    /// <param name="confirmUrl">Link that confirms the match query</param>
    /// <param name="matchQuery">Match query for setting up the email</param>
    FormattedEmail FormatMatchQueryConfirmationToUser(string confirmUrl, MatchQuery matchQuery);

    /// <summary>
    /// Sends information about a successful match to an organization
    /// </summary>
    /// <param name="matchQuery">Successfully matched match query</param>
    /// <param name="organization">Matched organization</param>
    FormattedEmail FormatMatchResultToOrganization(MatchQuery matchQuery, Organization organization);
}
