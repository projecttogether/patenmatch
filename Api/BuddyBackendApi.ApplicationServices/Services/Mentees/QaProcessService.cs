using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Repositories.Mentees;
using Microsoft.Extensions.Logging;

namespace BuddyBackendApi.ApplicationServices.Services.Mentees;

/// <summary>
/// Holds information about the result of a QA process
/// that may be displayed in the logs when executed
/// </summary>
public record QaProcessStats
{
    public int NumEmailsSent { get; init; }
    public int NumProcessed { get; init; }
}

/// <summary>
/// Implements the quality assurance (QA) process use-case.
/// After some time an email is sent to the refugee that asks him/her whether he/she has been contacted
/// by the organization. The email contains yes/no buttons.
/// When one of the buttons is clicked, the feedback is stored in the database.
/// </summary>
public class QaProcessService
{
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSendService _emailSendService;
    private readonly IMatchStatRepository _matchStatRepository;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly TokenService _tokenService;
    private readonly IUrlGenerator _urlGenerator;

    private readonly ILogger _logger;

    private static readonly TimeSpan ReportTokenLifetime = TimeSpan.FromDays(6 * 30);

    public QaProcessService(IEmailTemplateService emailTemplateService,
        IEmailSendService emailSendService,
        IMatchStatRepository matchStatRepository, IOrganizationRepository organizationRepository,
        TokenService tokenService,
        IUrlGenerator urlGenerator, ILogger<QaProcessService> logger)
    {
        _matchStatRepository = matchStatRepository;
        _organizationRepository = organizationRepository;
        _emailTemplateService = emailTemplateService;
        _emailSendService = emailSendService;
        _tokenService = tokenService;
        _urlGenerator = urlGenerator;

        _logger = logger;
    }

    /// <summary>
    /// Phase 1: Send emails to all match stats that
    ///     - are older than 4 weeks
    ///     - have a pending QA status
    /// </summary>
    public async Task<QaProcessStats> SendEmails()
    {
        // Retrieve all pending match stats that are older than 4 weeks
        var matchStats = (await _matchStatRepository.FindByCriteria(
            MatchStatQaState.Pending, 4 * 7, null)).ToList();

        // For these match stats, send an email
        var numEmailsSent = 0;
        foreach (var matchStat in matchStats)
        {
            // Don't do the QA process for non-matched entries
            if (matchStat.MatchedOrganizationId.HasValue)
            {
                // Generate token that includes the matchstat object
                // We need the full match stat here, because we will need to deanonymize in the future
                // based upon the email
                var token = _tokenService.EncodeToken(matchStat, ReportTokenLifetime);
                var contactedUrl = _urlGenerator.GenerateQaResultUrl(token, true);
                var nonContactedUrl = _urlGenerator.GenerateQaResultUrl(token, false);

                // Format and send email
                // If something doesn't work for some email, continue with the others, but still anonymize
                // and mark QaState as finished
                try
                {
                    var formattedEmail =
                        _emailTemplateService.FormatQaRequestToUser(matchStat, contactedUrl, nonContactedUrl);

                    await _emailSendService.Send(matchStat.Email, formattedEmail.Subject,
                        formattedEmail.HtmlContent,
                        formattedEmail.TextContent);

                    ++numEmailsSent;
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "error sending email");
                }
            }

            // Change the state and anonymize them immediately
            matchStat.Anonymize();
            matchStat.QaState = MatchStatQaState.EmailSent;
            await _matchStatRepository.Update(matchStat);
        }

        return new QaProcessStats()
        {
            NumProcessed = matchStats.Count,
            NumEmailsSent = numEmailsSent,
        };
    }

    /// <summary>
    /// Phase 2: Called when the user clicks the yes or no button.
    /// If the token is correct, store result in database.
    /// </summary>
    /// <param name="token"></param>
    /// <param name="contacted"></param>
    /// <returns>The match stat that was validates</returns>
    public async Task<MatchStat> ProcessAnswer(string token, bool contacted)
    {
        // Validate the token
        var decodedMatchStat = _tokenService.DecodeToken<MatchStat>(token);

        // If it's valid, store the result
        var matchStat = await _matchStatRepository.FindById(decodedMatchStat.Id);
        if (matchStat == null)
            throw new InvalidTokenException("Match stat doesn't exist anymore");

        // Result has already been submitted, just reply with the previous answer
        if (matchStat.QaState != MatchStatQaState.EmailSent)
            return matchStat;

        // Transition to new QA state
        matchStat.QaState = contacted switch
        {
            true => MatchStatQaState.Contacted,
            false => MatchStatQaState.NotContacted
        };

        await _matchStatRepository.Update(matchStat);

        // Send reminder to organization if not contacted
        if (!contacted && matchStat.MatchedOrganizationId.HasValue)
        {
            var matchedOrganization = await _organizationRepository.FindById(matchStat.MatchedOrganizationId.Value);
            if (matchedOrganization != null)
            {
                var formattedEmail =
                    _emailTemplateService.FormatQaReminderToOrganization(matchStat, matchedOrganization);
                await _emailSendService.Send(matchedOrganization.Email, formattedEmail.Subject,
                    formattedEmail.HtmlContent, formattedEmail.TextContent);
            }
        }

        return matchStat;
    }
}
