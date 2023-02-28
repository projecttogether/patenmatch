using Patenmatch.Application.Interfaces;
using Patenmatch.Application.Services.Locals;
using Patenmatch.Domain.Model;
using Patenmatch.Domain.Model.Mentees;

namespace Patenmatch.Application.Tests.Mocks;

public class StubEmailTemplateService : IEmailTemplateService
{
    private static FormattedEmail EmptyEmail()
    {
        return new FormattedEmail("", "", "");
    }

    public FormattedEmail FormatMatchQueryConfirmationToUser(string confirmUrl, MatchQuery matchQuery)
    {
        return EmptyEmail();
    }

    public FormattedEmail FormatMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        return EmptyEmail();
    }

    public FormattedEmail FormatQaRequestToUser(MatchStat matchStat, string contactedUrl, string nonContactedUrl)
    {
        return EmptyEmail();
    }

    public FormattedEmail FormatQaReminderToOrganization(MatchStat matchStat, Organization organization)
    {
        return EmptyEmail();
    }

    public FormattedEmail FormatLocalsContactOrganization(LocalContactData localContactData, Organization organization)
    {
        return EmptyEmail();
    }

    public FormattedEmail FormatLocalsConfirmToUser(LocalContactData localContactData, string organizationName)
    {
        return EmptyEmail();
    }
}
