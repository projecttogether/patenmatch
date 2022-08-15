using System.Linq;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services;

public class MatchServiceTest
{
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
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var matchService = new MatchService(organizationRepository, SetupScoreEvaluator());

        var matchQuery = new MatchQuery("Max", "Mustermann", "test@eample.com",
            new GeoPosition(0, 0), "23564", TargetGroup.Families, Language.English,
            "tests", "http://test.tld");
        var matches = (await matchService.FindMatches(matchQuery)).ToList();

        Assert.NotEmpty(matches);
        var match1 = matches.First(match => match.Organization.Name == "TestOrg1");
        var match2 = matches.First(match => match.Organization.Name == "TestOrg2");

        Assert.True(match1.Score > match2.Score);
    }

    [Fact]
    public async void ShouldFindCorrectTopMatch()
    {
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var matchService = new MatchService(organizationRepository, new OverallScoreEvaluator());

        var matchQuery = new MatchQuery("Max", "Mustermann", "test@eample.com",
            new GeoPosition(0, 0), "23564",TargetGroup.Families, Language.English,
            "tests", "http://test.tld");
        var topMatch = await matchService.FindTopMatch(matchQuery);

        Assert.NotNull(topMatch);
        Assert.Equal("TestOrg1", topMatch?.Organization.Name);
    }
}
