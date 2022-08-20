using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;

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
}
