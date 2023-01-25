using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;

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

    private FormattedEmail ParseAndRenderTemplateI18N(string name, string subjectStringId, Language language, object args)
    {
        var renderedHtml = _templateService.RenderTemplate($"Email/{name}.html.liquid",
            language, RenderMode.Html, args);
        var renderedText = _templateService.RenderTemplate($"Email/{name}.txt.liquid",
            language, RenderMode.Text, args);

        var subject = _i18NService.Translate(subjectStringId, language);
        return new FormattedEmail(subject, renderedHtml, renderedText);
    }

    private FormattedEmail ParseAndRenderTemplateNoI18N(string name, string subject, object args)
    {
        // The message is not subject to localization, so the language is assumed to be German
        const Language language = Language.German;

        var renderedHtml = _templateService.RenderTemplate($"Email/{name}.html.liquid",
            language, RenderMode.Html, args);
        var renderedText = _templateService.RenderTemplate($"Email/{name}.txt.liquid",
            language, RenderMode.Text, args);

        return new FormattedEmail(subject, renderedHtml, renderedText);
    }

    public FormattedEmail FormatMatchQueryConfirmationToUser(string confirmUrl, MatchQuery matchQuery)
    {
        return ParseAndRenderTemplateI18N("ConfirmEmail", "confirm_matchquery.subject",
            matchQuery.Language,
            new
             {
                 first_name = matchQuery.FirstName,
                 last_name = matchQuery.LastName,
                 confirm_url = confirmUrl,
                 integration_name = matchQuery.IntegrationName,
                 integration_url = matchQuery.IntegrationUrl,
             });
    }

    public FormattedEmail FormatMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        return ParseAndRenderTemplateNoI18N("MatchResult",
            "[Patenmatch] Neue Anfrage eines Mentees für Euer Patenprogramm",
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
        return ParseAndRenderTemplateI18N("QaRequest", "qa_request.subject", matchStat.Language,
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
        return ParseAndRenderTemplateNoI18N("QaReminder",
            "[Patenmatch] Reminder: 4 Wochen seit Vermittlung vergangen",
            new
            {
                organization_name = organization.Name,
                query_date = matchStat.CreatedAt,
            });
    }

    public FormattedEmail FormatLocalsContactOrganization(LocalContactData localContactData, Organization organization)
    {
        return ParseAndRenderTemplateNoI18N("Locals/ContactOrganization",
            "[Patenmatch] Neuer Local für Euer Patenprogramm",
            new
            {
                organization_name = organization.Name,
                first_name = localContactData.FirstName,
                last_name = localContactData.LastName,
                email = localContactData.Email,
                zip_code = localContactData.ZipCode,
                spoken_languages = localContactData.SpokenLanguages,
            });
    }

    public FormattedEmail FormatLocalsConfirmToUser(LocalContactData localContactData, string organizationName)
    {
        return ParseAndRenderTemplateI18N("Locals/ConfirmToUser",
            "locals.confirm_user.subject",
            localContactData.PageLanguage,
            new
            {
                organization_name = organizationName,
                first_name = localContactData.FirstName,
                last_name = localContactData.LastName,
            });
    }
}
