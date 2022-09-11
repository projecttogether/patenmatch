using System.Reflection;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using Scriban;

namespace BuddyBackendApi.Infrastructure.ScribanTemplating.Services;

public class ScribanEmailTemplateService : IEmailTemplateService
{
    private static readonly Dictionary<string, Dictionary<Language, string>> Subjects = new()
    {
        {"confirm-email", new() {
            {Language.Arabic, "[Patenmatch] يرجى تأكيد طلبك للحصول على مرافق"},
            {Language.German, "[Patenmatch] Bestätige deine Anfrage für einen Paten / eine Patin"},
            {Language.English, "[Patenmatch] Please confirm your request for a peer"},
            {Language.Ukrainian, "[Patenmatch] Будь ласка, підтвердіть свій запит на отримання наставницької допомоги"},
        }},
        {"match-result", new() {
            {Language.German, "[Patenmatch] Neue Anfrage eines Mentees für Euer Patenprogramm"}
        }}
    };

    private string GetTemplateContent(string name)
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        var fullPath = Path.Combine(Path.GetDirectoryName(assemblyPath)!, "Templates", "Email", name);
        return File.ReadAllText(fullPath);
    }

    private FormattedEmail ParseAndRenderTemplate(string name, Language language, object args)
    {
        var languageCode = LanguageHelpers.ToCode(language);

        var templateHtml = Template.Parse(GetTemplateContent($"{name}.{languageCode}.html"));
        var renderedHtml = templateHtml.Render(args);

        var templateText = Template.Parse(GetTemplateContent($"{name}.{languageCode}.txt"));
        var renderedText = templateText.Render(args);

        var subject = Subjects[name][language];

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

        return ParseAndRenderTemplate("confirm-email", matchQuery.Language, args);
    }

    public FormattedEmail FormatMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        var args = new
        {
            organization_name = organization.Name,
            first_name = matchQuery.FirstName,
            last_name = matchQuery.LastName,
            email = matchQuery.Email,
            language = LanguageHelpers.ToHumanFriendlyGerman(matchQuery.Language),
            target_group_name = TargetGroupNames.Get(matchQuery.TargetGroup, Language.German).Name,
            postal_address = matchQuery.PostalAddress,
        };

        return ParseAndRenderTemplate("match-result", Language.German, args);
    }

    public FormattedEmail FormatQaRequestToUser(MatchStat matchStat, string contactedUrl, string nonContactedUrl)
    {
        // TODO: Add a real template here
        var html = $@"
<a href='{contactedUrl}'>Yes</a>
<a href='{nonContactedUrl}'>No</a>
";
        var text = $"Yes: {contactedUrl}\nNo: {nonContactedUrl}";

        return new FormattedEmail("[Patenmatch] QA process (test)", html, text);
    }
}
