using System;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.ApplicationServices.Tests.Mocks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using BuddyBackendApi.DomainServices.Tests.Mocks.Mentees;
using Microsoft.Extensions.Logging;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Mentees;

public class QaProcessServiceTest
{
    private record Deps(
        FakeMatchStatRepository MatchStatRepository,
        FakeOrganizationRepository OrganizationRepository,
        SpyEmailSendService EmailSendService,
        TokenService TokenService);

    private async Task<(QaProcessService, Deps)> NewQaProcessService()
    {
        var fakeMatchStatRepo = new FakeMatchStatRepository();
        var fakeOrganizationRepo = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var stubEmailTemplateService = new StubEmailTemplateService();
        var spyEmailSendService = new SpyEmailSendService();
        var logger = LoggerFactory.Create(builder => { }).CreateLogger<QaProcessService>();
        var tokenService = new TokenService(new JwtOptions()
        {
            Secret = "asdfasjdfjasdjfajksdf",
            Issuer = "test",
        });
        var stubUrlGenerator = new StubUrlGenerator();

        var qaProcessService = new QaProcessService(stubEmailTemplateService, spyEmailSendService,
            fakeMatchStatRepo, fakeOrganizationRepo, tokenService, stubUrlGenerator, logger);
        return (qaProcessService, new Deps(fakeMatchStatRepo, fakeOrganizationRepo, spyEmailSendService, tokenService));
    }

    private MatchStat NewMatchStatWithCreationDateAndStatus(DateTime createdAt, MatchStatQaState state,
        Organization? matchedOrganization)
    {
        return new MatchStat(Guid.NewGuid(), "Max", "Mustermann", "test@example.com",
            new GeoPosition(0, 0), TargetGroup.Adolescent, Language.English, "", "",
            matchedOrganization?.Id)
        {
            CreatedAt = createdAt,
            QaState = state
        };
    }

    [Fact]
    public async Task ShouldNotSendAnyEmailsToOrganizationIfNoOrganizationMatchesCriteria()
    {
        // Given a qa service with two organizations that don't match the QA process criteria
        var (qaProcessService, deps) = await NewQaProcessService();
        var organization = deps.OrganizationRepository.First;

        // time doesn't qualify
        await deps.MatchStatRepository.Create(
            NewMatchStatWithCreationDateAndStatus(DateTime.Today, MatchStatQaState.Pending, organization));
        // state doesn't qualify
        await deps.MatchStatRepository.Create(
            NewMatchStatWithCreationDateAndStatus(DateTime.MinValue, MatchStatQaState.Contacted, organization));
        // matched (organization) doesn't qualify
        await deps.MatchStatRepository.Create(
            NewMatchStatWithCreationDateAndStatus(DateTime.MinValue, MatchStatQaState.Pending, null));

        // When the QA process is launched
        await qaProcessService.SendEmails();

        // Then no emails should have been sent
        Assert.False(deps.EmailSendService.EmailSent);
    }

    [Fact]
    public async Task ShouldNotSendAnyEmailsToOrganizationIfTwoOrganizationsMatchCriteria()
    {
        // Given a qa service with two organizations that match the QA process criteria
        var (qaProcessService, deps) = await NewQaProcessService();
        var organization = deps.OrganizationRepository.First;

        await deps.MatchStatRepository.Create(NewMatchStatWithCreationDateAndStatus(
            DateTime.MinValue, MatchStatQaState.Pending, organization));
        await deps.MatchStatRepository.Create(NewMatchStatWithCreationDateAndStatus(
            DateTime.Now.Subtract(new TimeSpan(100, 0,0, 0)),
            MatchStatQaState.Pending, organization));

        // When the QA process is launched
        await qaProcessService.SendEmails();

        // Then two emails should have been sent
        var sentEmails = deps.EmailSendService.Emails;
        Assert.Equal(2, sentEmails.Count);
    }

    [Fact]
    public async Task ShouldAnononymizeDatasetsAfterQaProcess()
    {
        // Given a qa service with an organization that matches the QA process criteria
        var (qaProcessService, deps) = await NewQaProcessService();
        var organization = deps.OrganizationRepository.First;

        var matchStat = NewMatchStatWithCreationDateAndStatus(DateTime.MinValue, MatchStatQaState.Pending,
            organization);
        Assert.NotEmpty(matchStat.FirstName);
        await deps.MatchStatRepository.Create(matchStat);

        // When the QA process is launched
        await qaProcessService.SendEmails();

        // Then the data should not contain a valid email and name anymore
        var matchStatFromDb = await deps.MatchStatRepository.FindById(matchStat.Id);
        Assert.NotNull(matchStatFromDb);
        Assert.Empty(matchStatFromDb!.FirstName);
        Assert.Empty(matchStatFromDb.LastName);
        Assert.Empty(matchStatFromDb.Email);
    }

    [Fact]
    public async Task ShouldValidateAndStoreCorrectResultForContacted()
    {
        // Given a qa service and a match stat token with the state "EmailSent"
        var (qaProcessService, deps) = await NewQaProcessService();
        var organization = deps.OrganizationRepository.First;

        var matchStat = NewMatchStatWithCreationDateAndStatus(DateTime.Now, MatchStatQaState.EmailSent, organization);
        await deps.MatchStatRepository.Create(matchStat);
        var token = deps.TokenService.EncodeToken(matchStat, TimeSpan.FromHours(1));

        // When it is validated and the result is stored (2nd process step)
        await qaProcessService.ProcessAnswer(token, true);

        // Then the entry in the database should've transitioned to the state 'Contacted'
        var matchStatFromDb = await deps.MatchStatRepository.FindById(matchStat.Id);
        Assert.NotNull(matchStatFromDb);
        Assert.Equal(MatchStatQaState.Contacted, matchStatFromDb!.QaState);
    }

    [Fact]
    public async Task ShouldSendReminderEmailInCaseOfNotContacted()
    {
        // Given a qa service and a match stat token with the state "EmailSent"
        var (qaProcessService, deps) = await NewQaProcessService();
        var matchedOrganization = deps.OrganizationRepository.First;
        var matchStat = NewMatchStatWithCreationDateAndStatus(DateTime.Now, MatchStatQaState.EmailSent,
            matchedOrganization);
        await deps.MatchStatRepository.Create(matchStat);
        var token = deps.TokenService.EncodeToken(matchStat, TimeSpan.FromHours(1));

        // When it is validated and the email reminder email is sent to the org
        await qaProcessService.ProcessAnswer(token, false);

        // Then an email should have been sent to the organization
        Assert.True(deps.EmailSendService.EmailSent);
        Assert.Equal(deps.EmailSendService.Emails.Last().Destination, matchedOrganization.Email);
    }
}
