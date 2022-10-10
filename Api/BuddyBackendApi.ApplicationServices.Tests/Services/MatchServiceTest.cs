using System.Linq;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.ScoreEvaluators;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services;

public class MatchServiceTest
{
    private static ScoreEvaluatorService SetupScoreEvaluator()
    {
        var evaluator = new ScoreEvaluatorService();
        evaluator.AddEvaluator(new CapacityScoreEvaluator(), 1.0);
        evaluator.AddEvaluator(new LocationScoreEvaluator(50), 10.0);
        return evaluator;
    }

    [Fact]
    public async void ShouldTestOrg1ShouldHaveHigherScore()
    {
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var matchService = new MatchService(organizationRepository, SetupScoreEvaluator());

        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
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
        var matchService = new MatchService(organizationRepository, new ScoreEvaluatorService());

        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
        var topMatch = await matchService.FindTopMatch(matchQuery);

        Assert.NotNull(topMatch);
        Assert.Equal("TestOrg1", topMatch?.Organization.Name);
    }

    [Fact]
    public async void ShouldNotIncludeDisabledOrgsInMatch()
    {
        // Given two disabled organizations
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity(false);
        var matchService = new MatchService(organizationRepository, new ScoreEvaluatorService());

        // When we try to find a matches
        var matches = await matchService.FindMatches(
            OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1());

        // Then we should get no matches
        Assert.Empty(matches);
    }
}
