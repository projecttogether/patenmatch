using System.Collections.Generic;
using System.Linq;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Mentees;

public class MatchServiceTest
{
    private static MatchScoreEvaluatorService<MatchQuery> SetupScoreEvaluator()
    {
        var evaluator = new MatchScoreEvaluatorService<MatchQuery>();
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
        var matchService = new MatchService(organizationRepository, new MatchScoreEvaluatorService<MatchQuery>());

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
        var matchService = new MatchService(organizationRepository, new MatchScoreEvaluatorService<MatchQuery>());

        // When we try to find a matches
        var matches = await matchService.FindMatches(
            OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1());

        // Then we should get no matches
        Assert.Empty(matches);
    }

    [Fact]
    public async void ShouldMatchToExactPlzIfMaxDistanceIsZero()
    {
        // Given an organization with maxDistance=0 and a match service
        var fakeOrganizationRepository = new FakeOrganizationRepository();
        var targetGroups = new List<TargetGroup>() { TargetGroup.Families };
        await fakeOrganizationRepository.CreateOrganization(true, true, "TestOrg1",
            "t@e.com", "", targetGroups, new GeoPosition(0, 0), "00000",
            0, 3, "");

        var matchService = new MatchService(fakeOrganizationRepository, SetupScoreEvaluator());

        // When we try to find a match
        var match = await matchService.FindTopMatch(new MatchQuery("", "",
            "", new GeoPosition(0, 0), "00000", TargetGroup.Families,
            Language.English, "", ""));

        // Then there should be a match
        Assert.NotNull(match);
        Assert.Equal(fakeOrganizationRepository.First.Id, match.Organization.Id);
    }
}
