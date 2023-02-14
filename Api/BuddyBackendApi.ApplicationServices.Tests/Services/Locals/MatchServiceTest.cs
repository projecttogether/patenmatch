using System.Collections.Generic;
using System.Linq;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.Locals;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using BuddyBackendApi.Infrastructure.AWSStubs.Services;
using Patenmatch.Infrastructure.ImageSharp;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Locals;

public class MatchServiceTest
{
    private static MatchScoreEvaluatorService<SearchQuery> SetupScoreEvaluator()
    {
        var evaluator = new MatchScoreEvaluatorService<SearchQuery>();
        evaluator.AddEvaluator(new LocationScoreEvaluator(50), 10.0);
        return evaluator;
    }

    private static MatchService NewMatchService(IOrganizationRepository organizationRepository)
    {
        var geoResolveService = new StubGeoResolveService();
        var organizationService = new OrganizationService(organizationRepository, geoResolveService,
            new FakeOrganizationLogoUploadService(), new ImageSharpConvertScaleService());
        var matchService = new MatchService(geoResolveService, SetupScoreEvaluator(), organizationRepository,
            organizationService);

        return matchService;
    }

    [Fact]
    public async void ShouldTestOrg1ShouldHaveHigherScore()
    {
        var matchService = NewMatchService(await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity());
        var matches = (await matchService.FindMatches(0,
            new List<TargetGroup>() { TargetGroup.Families })).ToList();

        Assert.NotEmpty(matches);
        var match1 = matches.First(match => match.Organization.Name == "TestOrg1");
        var match2 = matches.First(match => match.Organization.Name == "TestOrg2");

        Assert.True(match1.Score > match2.Score);
    }

    [Fact]
    public async void ShouldMatchOnlyOrganizationsWithSearchedTargetGroups()
    {
        // Given a match service and an organization repository with one organization and two target groups
        var organizationRepository = new FakeOrganizationRepository();
        var matchService = NewMatchService(organizationRepository);
        await organizationRepository.Create(
            OrganizationTestDataBuilder.WithTargetGroups(TargetGroup.Families, TargetGroup.Children));

        // When the match is processed for one including target group, then it should return a result
        Assert.Single(await matchService.FindMatches(0, new List<TargetGroup>() { TargetGroup.Families }));

        // When the match is processed for one including and one excluding target group, then it should return a result (its an OR/one-of combination)
        Assert.Single(await matchService.FindMatches(0, new List<TargetGroup>() { TargetGroup.Families, TargetGroup.Adolescent }));

        // When the match is processed for one excluding target group, then it should not return a result
        Assert.Empty(await matchService.FindMatches(0, new List<TargetGroup>() { TargetGroup.Adolescent }));

        // When the match is processed for empty target groups (match all), then it should return a result
        Assert.Single(await matchService.FindMatches(0, new List<TargetGroup>() { }));
    }
}
