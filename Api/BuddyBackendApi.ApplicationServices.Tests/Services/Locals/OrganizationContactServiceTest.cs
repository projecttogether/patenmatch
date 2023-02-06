using System;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.ApplicationServices.Tests.Mocks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using BuddyBackendApi.DomainServices.Tests.Mocks.Locals;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Locals;

public class OrganizationContactServiceTest
{
    private record Deps(
        SpyEmailSendService EmailSendService,
        StubGeoResolveService GeoResolveService,
        FakeOrganizationRepository OrganizationRepository,
        FakeContactOrganizationStatRepository ContactOrganizationStatRepository,
        StubCaptchaVerifierService CaptchaVerifierService
    );

    private static (OrganizationContactService, Deps) NewOrganizationContactService()
    {
        var deps = new Deps(new SpyEmailSendService(), new StubGeoResolveService(),
            new FakeOrganizationRepository(), new FakeContactOrganizationStatRepository(),
            new StubCaptchaVerifierService());

        var organizationContactService = new OrganizationContactService(new StubEmailTemplateService(),
            deps.EmailSendService, deps.GeoResolveService, deps.CaptchaVerifierService, deps.OrganizationRepository,
            deps.ContactOrganizationStatRepository);
        return (organizationContactService, deps);
    }

    private Task ContactOrganization(OrganizationContactService organizationContactService, Organization org)
    {
        return organizationContactService.ContactOrganization(new LocalContactData("Max", "Mustermann",
            "max@mustermann.com", 23564, "Deutsch, Englisch", Language.English,
            Array.Empty<TargetGroup>()), org.Id, "");
    }

    [Fact]
    public async void ShouldSendEmailToOrganizationWhenOrganizationContacted()
    {
        // Given an OrganizationContactService with a organization repo with one organization
        var (organizationContactService, deps) = NewOrganizationContactService();
        var org = OrganizationTestDataBuilder.Any();
        await deps.OrganizationRepository.Create(org);

        // When contact to the organization is established by the local
        ContactOrganization(organizationContactService, org);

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
        ContactOrganization(organizationContactService, org);

        // Then an email should be send to the organization
        Assert.Contains(deps.EmailSendService.Emails, email => email.Destination.Contains("max@mustermann.com"));
    }

    [Fact]
    public async void ShouldStoreStatWhenOrganizationContacted()
    {
        // Given an OrganizationContactService with a organization repo with one organization
        var (organizationContactService, deps) = NewOrganizationContactService();
        var org = OrganizationTestDataBuilder.Any();
        await deps.OrganizationRepository.Create(org);
        Assert.Empty(deps.ContactOrganizationStatRepository.Stats);

        // When contact to the organization is established by the local
        ContactOrganization(organizationContactService, org);

        // Then it should've stored a stat
        Assert.Single(deps.ContactOrganizationStatRepository.Stats);
        Assert.Contains(deps.ContactOrganizationStatRepository.Stats, stat => stat.OrganizationId == org.Id);
    }
}
