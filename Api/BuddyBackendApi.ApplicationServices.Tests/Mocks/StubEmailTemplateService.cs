using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;

namespace BuddyBackendApi.ApplicationServices.Tests.Mocks;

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
