using System.Linq;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Locals;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Locals;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Services.Locals;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using BuddyBackendApi.Infrastructure.AWSStubs.Services;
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

    [Fact]
    public async void ShouldTestOrg1ShouldHaveHigherScore()
    {
        var organizationRepository = await OrganizationTestDataBuilder.TwoWithDifferentLocationAndCapacity();
        var geoResolveService = new StubGeoResolveService();
        var organizationService = new OrganizationService(organizationRepository, geoResolveService,
            new FakeOrganizationLogoUploadService());
        var matchService = new MatchService(geoResolveService, SetupScoreEvaluator(), organizationRepository,
            organizationService);

        var matches = (await matchService.FindMatches(0, TargetGroup.Families)).ToList();

        Assert.NotEmpty(matches);
        var match1 = matches.First(match => match.Organization.Name == "TestOrg1");
        var match2 = matches.First(match => match.Organization.Name == "TestOrg2");

        Assert.True(match1.Score > match2.Score);
    }
}
