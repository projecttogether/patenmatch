using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services;

public class MatchServiceTest
{
    private static async Task CreateTestOrgs(IOrganizationRepository organizationRepository)
    {
        var purposes = new List<Purpose>() { Purpose.Families };

        await organizationRepository.CreateOrganization("TestOrg1", "t@e.com",
            purposes, new GeoPosition(0, 0),
            200, 3);

        await organizationRepository.CreateOrganization("TestOrg2", "t@e.com",
            purposes, new GeoPosition(1, 0),
            200, 1);
    }

    private static OverallScoreEvaluator SetupScoreEvaluator()
    {
        var evaluator = new OverallScoreEvaluator();
        evaluator.AddEvaluator(new CapacityScoreEvaluator(), 1.0);
        evaluator.AddEvaluator(new LocationScoreEvaluator(50), 10.0);
        return evaluator;
    }

    [Fact]
    public async void ShouldTestOrg1ShouldHaveHigherScore()
    {
        var fakeOrganizationRepository = new FakeOrganizationRepository();
        await CreateTestOrgs(fakeOrganizationRepository);
        var matchService = new MatchService(fakeOrganizationRepository, SetupScoreEvaluator());

        var matchQuery = new MatchQuery("Max", "Mustermann", "test@eample.com",
            new GeoPosition(0, 0), Purpose.Families);
        var matches = (await matchService.FindMatches(matchQuery)).ToList();

        Assert.NotEmpty(matches);
        var match1 = matches.First(match => match.Organization.Name == "TestOrg1");
        var match2 = matches.First(match => match.Organization.Name == "TestOrg2");

        Assert.True(match1.Score > match2.Score);
    }

    [Fact]
    public async void ShouldFindCorrectTopMatch()
    {
        var fakeOrganizationRepository = new FakeOrganizationRepository();
        await CreateTestOrgs(fakeOrganizationRepository);
        var matchService = new MatchService(fakeOrganizationRepository, new OverallScoreEvaluator());

        var matchQuery = new MatchQuery("Max", "Mustermann", "test@eample.com",
            new GeoPosition(0, 0), Purpose.Families);
        var topMatch = await matchService.FindTopMatch(matchQuery);

        Assert.NotNull(topMatch);
        Assert.Equal("TestOrg1", topMatch?.Organization.Name);
    }
}
