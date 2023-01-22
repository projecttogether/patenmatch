using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;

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

    /// <summary>
    /// Formats an email for a QA request to ask the user whether he/she has been contacted by an organization
    /// </summary>
    /// <param name="matchStat">Affected match stat</param>
    /// <param name="contactedUrl">Confirmation url for the contacted case (shown as a button)</param>
    /// <param name="nonContactedUrl">Confirmation url for the non-contacted case (shown as a button)</param>
    /// <returns>A formatted email</returns>
    FormattedEmail FormatQaRequestToUser(MatchStat matchStat, string contactedUrl, string nonContactedUrl);

    /// <summary>
    /// Formats an email as part of the QA process that reminds an organization to answer a match result
    /// </summary>
    /// <param name="matchStat">Affected match stat</param>
    /// <param name="organization">Organization the match was matched with</param>
    /// <returns></returns>
    FormattedEmail FormatQaReminderToOrganization(MatchStat matchStat, Organization organization);

    /// <summary>
    /// Formats an email that is sent when a local tries to contact an organization
    /// </summary>
    /// <param name="localContactData"></param>
    /// <param name="organization"></param>
    /// <returns></returns>
    FormattedEmail FormatLocalsContactOrganization(LocalContactData localContactData, Organization organization);

    /// <summary>
    /// Formats an email that is sent as a confirmation to the user who requested to contact the organization
    /// </summary>
    /// <param name="localContactData"></param>
    /// <param name="organizationName"></param>
    /// <returns></returns>
    FormattedEmail FormatLocalsConfirmToUser(LocalContactData localContactData, string organizationName);
}
