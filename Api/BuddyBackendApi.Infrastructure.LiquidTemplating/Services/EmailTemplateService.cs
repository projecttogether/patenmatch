using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Infrastructure.LiquidTemplating.Services;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly ITemplateService _templateService;
    private readonly II18NService _i18NService;

    public EmailTemplateService(ITemplateService templateService, II18NService i18NService)
    {
        _templateService = templateService;
        _i18NService = i18NService;
    }

    private FormattedEmail ParseAndRenderTemplate(string name, string subjectStringId, Language language, object args)
    {
        var renderedHtml = _templateService.RenderTemplate($"Email/{name}.html.liquid",
            language, RenderMode.Html, args);
        var renderedText = _templateService.RenderTemplate($"Email/{name}.txt.liquid",
            language, RenderMode.Text, args);

        var subject = _i18NService.Translate(subjectStringId, language);
        return new FormattedEmail(subject, renderedHtml, renderedText);
    }

    public FormattedEmail FormatMatchQueryConfirmationToUser(string confirmUrl, MatchQuery matchQuery)
    {
        var args = new
        {
            first_name = matchQuery.FirstName,
            last_name = matchQuery.LastName,
            confirm_url = confirmUrl,
            integration_name = matchQuery.IntegrationName,
            integration_url = matchQuery.IntegrationUrl,
        };

        return ParseAndRenderTemplate("ConfirmEmail", "backend.confirm_matchquery.subject",
            matchQuery.Language, args);
    }

    public FormattedEmail FormatMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        return ParseAndRenderTemplate("MatchResult", "backend.match_result.subject", Language.German,
            new
            {
                organization_name = organization.Name,
                first_name = matchQuery.FirstName,
                last_name = matchQuery.LastName,
                email = matchQuery.Email,
                language = LanguageHelpers.ToHumanFriendlyGerman(matchQuery.Language),
                target_group_name = TargetGroupNames.Get(matchQuery.TargetGroup).Name,
                postal_address = matchQuery.PostalAddress,
            });
    }

    public FormattedEmail FormatQaRequestToUser(MatchStat matchStat, string contactedUrl, string nonContactedUrl)
    {
        return ParseAndRenderTemplate("QaRequest", "backend.qa_request.subject", matchStat.Language,
            new
            {
                first_name = matchStat.FirstName,
                last_name = matchStat.LastName,
                integration_name = matchStat.IntegrationName,
                integration_url = matchStat.IntegrationUrl,
                url_yes = contactedUrl,
                url_no = nonContactedUrl,
            });
    }

    public FormattedEmail FormatQaReminderToOrganization(MatchStat matchStat, Organization organization)
    {
        return ParseAndRenderTemplate("QaReminder", "backend.qa_reminder.subject", matchStat.Language,
            new
            {
                organization_name = organization.Name,
                query_date = matchStat.CreatedAt,
            });
    }
}
