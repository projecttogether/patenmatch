using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.ApplicationServices.Tests.Mocks;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks.Mentees;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Mentees;

public class MatchProcessServiceTest
{
    private async Task<(MatchProcessService, SpyEmailSendService, FakeMatchStatRepository)> NewMatchProcessService()
    {
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var evaluator = new MatchScoreEvaluatorService<MatchQuery>();
        evaluator.AddEvaluator(new CapacityScoreEvaluator(), 1);
        var matchService = new MatchService(organizationRepository, evaluator);
        var matchQueryTokenService = new TokenService(new JwtOptions()
        {
            Secret = "asdfasjdfjasdjfajksdf",
            Issuer = "test",
        });

        var fakeMatchStatRepo = new FakeMatchStatRepository();
        var matchStatService = new MatchStatService(fakeMatchStatRepo);
        var stubUrlGenerator = new StubUrlGenerator();
        var stubEmailTemplateService = new StubEmailTemplateService();

        var spyEmailSendService = new SpyEmailSendService();
        return (new MatchProcessService(matchService, matchQueryTokenService, matchStatService,
            new StubGeoResolveService(), stubEmailTemplateService, spyEmailSendService, stubUrlGenerator),
            spyEmailSendService, fakeMatchStatRepo);
    }

    [Fact]
    public async Task ShouldSendEmailInCaseOfSuccessfulMatch()
    {
        var (matchProcessService, spyEmailService, _) = await NewMatchProcessService();

        var matchFound = await matchProcessService.RunMatchProcess(
            OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1());

        Assert.True(matchFound);
        Assert.True(spyEmailService.EmailSent);
    }

    [Fact]
    public async Task ShouldNotSendEmailInCaseOfNoMatch()
    {
        var (matchProcessService, spyEmailService, _) = await NewMatchProcessService();

        var matchFound = await matchProcessService.RunMatchProcess(
            OrganizationTestDataBuilder.NewMatchQueryNoMatch());

        Assert.False(matchFound);
        Assert.False(spyEmailService.EmailSent);
    }

    [Fact]
    public async Task ShouldStoreAMatchStatForSuccessfulMatch()
    {
        // Given a match process service
        var (matchProcessService, _, matchStatRepository) = await NewMatchProcessService();

        // When a match process is run with match data that leads to a successful match
        var matchFound = await matchProcessService.RunMatchProcess(
            OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1());
        Assert.True(matchFound);

        // Then there should be a match stat
        Assert.Single(await matchStatRepository.FindAll());
    }

    [Fact]
    public async Task ShouldStoreAMatchStatForNoMatch()
    {
        // Given a match process service
        var (matchProcessService, _, matchStatRepository) = await NewMatchProcessService();

        // When a match process is run with match data that leads to a successful match
        var matchFound = await matchProcessService.RunMatchProcess(
            OrganizationTestDataBuilder.NewMatchQueryNoMatch());
        Assert.False(matchFound);

        // Then there should be a match stat
        Assert.Single(await matchStatRepository.FindAll());
    }

    [Fact]
    public async Task ShouldNotStoreMultipleMatchStatsForTheSameMatchQuery()
    {
        // Given a match process service
        var (matchProcessService, _, matchStatRepository) = await NewMatchProcessService();

        // When a match process is run with match data that leads to a successful match
        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
        Assert.True(await matchProcessService.RunMatchProcess(matchQuery)); // 1st time
        Assert.True(await matchProcessService.RunMatchProcess(matchQuery)); // 2nd time

        // Then there should only be a single match stat
        Assert.Single(await matchStatRepository.FindAll());
    }

    [Fact]
    public void ShouldBuildCorrectMatchRedirectUrlNoExistingParams()
    {
        var redirectUrl = MatchProcessService.BuildMatchRedirectUrl("https://example.com/some", true);

        Assert.Equal("https://example.com:443/some?match_found=true", redirectUrl);
    }

    [Fact]
    public void ShouldBuildCorrectMatchRedirectUrlComplexExistingParams()
    {
        var redirectUrl = MatchProcessService.BuildMatchRedirectUrl("http://example.com/some?test=abc",
            false);

        Assert.Equal("http://example.com:80/some?test=abc&match_found=false", redirectUrl);
    }
}
