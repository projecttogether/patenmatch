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

        var spyEmailService = new SpyEmailService();
        return (new MatchProcessService(matchService, new StubGeoResolveService(), spyEmailService), spyEmailService);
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
}
