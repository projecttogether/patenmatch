using System;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Tests.Mocks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using Microsoft.Extensions.Logging;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services;

public class QaProcessServiceTest
{
    private record Deps(
        FakeMatchStatRepository MatchStatRepository,
        SpyEmailSendService EmailSendService,
        TokenService TokenService);

    private (QaProcessService, Deps) NewQaProcessService()
    {
        var fakeMatchStatRepo = new FakeMatchStatRepository();
        var stubEmailTemplateService = new StubEmailTemplateService();
        var spyEmailSendService = new SpyEmailSendService();
        var logger = LoggerFactory.Create(builder => { }).CreateLogger<QaProcessService>();
        var tokenService = new TokenService(new JwtOptions()
        {
            Secret = "asdfasjdfjasdjfajksdf",
            Issuer = "test",
            HoursValid = 1,
        });
        var stubUrlGenerator = new StubUrlGenerator();

        var qaProcessService = new QaProcessService(stubEmailTemplateService, spyEmailSendService,
            logger, tokenService, fakeMatchStatRepo, stubUrlGenerator);
        return (qaProcessService, new Deps(fakeMatchStatRepo, spyEmailSendService, tokenService));
    }

    private MatchStat NewMatchStatWithCreationDateAndStatus(DateTime createdAt, MatchStatQaState state)
    {
        return new MatchStat(Guid.NewGuid(), "Max", "Mustermann", "test@example.com",
            new GeoPosition(0, 0), TargetGroup.Adolescent, Language.English, "", "",
            Guid.NewGuid())
        {
            CreatedAt = createdAt,
            QaState = state
        };
    }

    [Fact]
    public async Task ShouldNotSendAnyEmailsToOrganizationIfNoOrganizationMatchesCriteria()
    {
        // Given a qa service with two organizations that don't match the QA process criteria
        var (qaProcessService, deps) = NewQaProcessService();

        await deps.MatchStatRepository.Create(
            NewMatchStatWithCreationDateAndStatus(DateTime.Today, MatchStatQaState.Pending));
        await deps.MatchStatRepository.Create(
            NewMatchStatWithCreationDateAndStatus(DateTime.MinValue, MatchStatQaState.Contacted));

        // When the QA process is launched
        await qaProcessService.SendEmails();

        // Then no emails should have been sent
        Assert.False(deps.EmailSendService.EmailSent);
    }

    [Fact]
    public async Task ShouldNotSendAnyEmailsToOrganizationIfTwoOrganizationsMatchCriteria()
    {
        // Given a qa service with two organizations that match the QA process criteria
        var (qaProcessService, deps) = NewQaProcessService();
        await deps.MatchStatRepository.Create(NewMatchStatWithCreationDateAndStatus(
            DateTime.MinValue, MatchStatQaState.Pending));
        await deps.MatchStatRepository.Create(NewMatchStatWithCreationDateAndStatus(
            DateTime.Now.Subtract(new TimeSpan(100, 0,0, 0)), MatchStatQaState.Pending));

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
        var (qaProcessService, deps) = NewQaProcessService();
        var matchStat = NewMatchStatWithCreationDateAndStatus(DateTime.MinValue, MatchStatQaState.Pending);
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
        var (qaProcessService, deps) = NewQaProcessService();
        var matchStat = NewMatchStatWithCreationDateAndStatus(DateTime.Now, MatchStatQaState.EmailSent);
        await deps.MatchStatRepository.Create(matchStat);
        var token = deps.TokenService.EncodeToken(matchStat);

        // When it is validated and the result is stored (2nd process step)
        await qaProcessService.ValidateAnswerAndStoreResult(token, true);

        // Then the entry in the database should've transitioned to the state 'Contacted'
        var matchStatFromDb = await deps.MatchStatRepository.FindById(matchStat.Id);
        Assert.NotNull(matchStatFromDb);
        Assert.Equal(MatchStatQaState.Contacted, matchStatFromDb!.QaState);
    }
}
