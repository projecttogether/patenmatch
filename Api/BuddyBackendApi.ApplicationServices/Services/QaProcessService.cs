using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using Microsoft.Extensions.Logging;

namespace BuddyBackendApi.ApplicationServices.Services;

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
    private readonly IMatchStatRepository _matchStatRepository;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSendService _emailSendService;
    private readonly TokenService _tokenService;
    private readonly IUrlGenerator _urlGenerator;

    private readonly ILogger _logger;

    public QaProcessService(IEmailTemplateService emailTemplateService,
        IEmailSendService emailSendService, ILogger<QaProcessService> logger, TokenService tokenService,
        IMatchStatRepository matchStatRepository, IUrlGenerator urlGenerator)
    {
        _matchStatRepository = matchStatRepository;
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
            MatchStatQaState.Pending, 4 * 7)).ToList();

        // For these match stats, send an email
        var numEmailsSent = 0;
        foreach (var matchStat in matchStats)
        {
            // If something doesn't work for some email, continue with the others
            try
            {
                // Generate token that includes the matchstat object
                // We need the full match stat here, because we will need to deanonymize in the future
                // based upon the email
                var token = _tokenService.EncodeToken(matchStat);
                var contactedUrl = _urlGenerator.GenerateQaResultUrl(token, true);
                var nonContactedUrl = _urlGenerator.GenerateQaResultUrl(token, false);

                // Format and send email
                var formattedEmail = _emailTemplateService.FormatQaRequestToUser(matchStat, contactedUrl, nonContactedUrl);
                await _emailSendService.Send(matchStat.Email, formattedEmail.Subject, formattedEmail.HtmlContent,
                    formattedEmail.TextContent);

                // Change the state and anonymize them immediately
                matchStat.Anonymize();
                matchStat.QaState = MatchStatQaState.EmailSent;
                await _matchStatRepository.Update(matchStat);

                ++numEmailsSent;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "error sending email");
            }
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
    public async Task<MatchStat> ValidateAnswerAndStoreResult(string token, bool contacted)
    {
        // Validate the token
        var decodedMatchStat = _tokenService.DecodeToken<MatchStat>(token);

        // If it's valid, store the result
        var matchStat = await _matchStatRepository.FindById(decodedMatchStat.Id);
        if (matchStat == null)
            throw new InvalidTokenException("Match stat doesn't exist anymore");

        // Transition to new QA state
        matchStat.QaState = contacted switch
        {
            true => MatchStatQaState.Contacted,
            false => MatchStatQaState.NotContacted
        };

        await _matchStatRepository.Update(matchStat);
        return matchStat;
    }
}
