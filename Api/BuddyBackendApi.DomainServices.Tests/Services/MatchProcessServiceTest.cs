using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services;

public class MatchProcessServiceTest
{
    private async Task<(MatchProcessService, SpyEmailService)> NewMatchProcessService()
    {
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var evaluator = new OverallScoreEvaluator();
        evaluator.AddEvaluator(new CapacityScoreEvaluator(), 1);
        var matchService = new MatchService(organizationRepository, evaluator);
        var matchQueryTokenService = new MatchQueryTokenService(new JwtOptions()
        {
            Secret = "asdfasjdfjasdjfajksdf",
            Issuer = "test",
            HoursValid = 1,
        });

        var spyEmailService = new SpyEmailService();
        return (new MatchProcessService(matchService, matchQueryTokenService, new StubGeoResolveService(),
            spyEmailService), spyEmailService);
    }

    [Fact]
    public async Task ShouldSendEmailInCaseOfSuccessfulMatch()
    {
        var (matchProcessService, spyEmailService) = await NewMatchProcessService();

        var matchFound = await matchProcessService.RunMatchProcess(new MatchQuery("Max", "Mustermann",
            "test@example.com", new GeoPosition(0, 0), Purpose.Families));

        Assert.True(matchFound);
        Assert.True(spyEmailService.EmailSent);
    }

    [Fact]
    public async Task ShouldNotSendEmailInCaseOfNoMatch()
    {
        var (matchProcessService, spyEmailService) = await NewMatchProcessService();

        var matchFound = await matchProcessService.RunMatchProcess(new MatchQuery("Max", "Mustermann",
            "test@example.com", new GeoPosition(90, 100), Purpose.TestPurpose1));

        Assert.False(matchFound);
        Assert.False(spyEmailService.EmailSent);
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
