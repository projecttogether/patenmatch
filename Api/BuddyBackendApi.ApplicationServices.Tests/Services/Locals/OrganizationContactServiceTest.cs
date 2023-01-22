using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.ApplicationServices.Tests.Mocks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Locals;

public class OrganizationContactServiceTest
{
    private record Deps(
        SpyEmailSendService EmailSendService,
        FakeOrganizationRepository OrganizationRepository
    );

    private static (OrganizationContactService, Deps) NewOrganizationContactService()
    {
        var deps = new Deps(new SpyEmailSendService(), new FakeOrganizationRepository());

        var organizationContactService = new OrganizationContactService(new StubEmailTemplateService(),
            deps.EmailSendService, deps.OrganizationRepository);
        return (organizationContactService, deps);
    }

    [Fact]
    public async void ShouldSendEmailToOrganizationWhenOrganizationContacted()
    {
        // Given an OrganizationContactService with a organization repo with one organization
        var (organizationContactService, deps) = NewOrganizationContactService();
        var org = OrganizationTestDataBuilder.Any();
        await deps.OrganizationRepository.Create(org);

        // When contact to the organization is established by the local
        await organizationContactService.ContactOrganization(new LocalContactData("Max", "Mustermann",
            "max@mustermann.com", 23564, "Deutsch, Englisch", Language.English), org.Id);

        // Then an email should be send to the organization
        Assert.Contains(deps.EmailSendService.Emails, email => email.Destination.Contains(org.Email));
    }

    [Fact]
    public async void ShouldSendConfirmEmailToUserWhenOrganizationContacted()
    {
        // Given an OrganizationContactService with a organization repo with one organization
        var (organizationContactService, deps) = NewOrganizationContactService();
        var org = OrganizationTestDataBuilder.Any();
        await deps.OrganizationRepository.Create(org);

        // When contact to the organization is established by the local
        await organizationContactService.ContactOrganization(new LocalContactData("Max", "Mustermann",
            "max@mustermann.com", 23564, "Deutsch, Englisch", Language.English), org.Id);

        // Then an email should be send to the organization
        Assert.Contains(deps.EmailSendService.Emails, email => email.Destination.Contains("max@mustermann.com"));
    }
}
