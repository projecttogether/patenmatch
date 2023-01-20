using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Mentees;

public class MatchStatServiceTest
{
    private (MatchStatService, FakeMatchStatRepository) NewMatchStatService()
    {
        var fakeRepo = new FakeMatchStatRepository();
        return (new MatchStatService(fakeRepo), fakeRepo);
    }

    [Fact]
    public async Task ShouldStoreAMatchStat()
    {
        // Given a match service, a match query and a matched organization
        var (matchStatService, repo) = NewMatchStatService();
        var matchQuery = new MatchQuery("Max", "Mustermann", "test@example.com",
            new GeoPosition(10, 20), "23564", TargetGroup.Families, Language.English,
            "tests", "http://test.tld");
        var matchedOrg = new Organization(true, "test org", "test@example.com", new List<TargetGroup>() { }, 10);

        // When a match stat is stored
        await matchStatService.CreateMatchStatWithRandomizedLocation(matchQuery, matchedOrg);

        // Then there should be a stored match stat with randomized location
        var storedStat = (await repo.FindAll()).First();
        Assert.Equal(storedStat.MatchedOrganizationId, matchedOrg.Id);
        Assert.True(storedStat.Location.DistanceTo(matchQuery.Location) > Double.Epsilon);
    }
}
