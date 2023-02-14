using System;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Tests.Mocks.Mentees;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services.Mentees;

public class NotContactedServiceTest
{
    private record Deps(FakeMatchStatRepository MatchStatRepository);

    private (NotContactedService, Deps) NewNotContactedService()
    {
        var fakeMatchStatRepository = new FakeMatchStatRepository();
        var notContactedService = new NotContactedService(fakeMatchStatRepository);

        return (notContactedService, new Deps(fakeMatchStatRepository));
    }

    private MatchStat NewMatchStat(Guid organizationId, MatchStatQaState qaState)
    {
        return new MatchStat(Guid.NewGuid(), "Max", "Mustermann", "test@example.com",
            new GeoPosition(0, 0), TargetGroup.Families, Language.English, "",
            "", organizationId)
        {
            QaState = qaState
        };
    }

    [Fact]
    public async Task ShouldGetCorrectNotContactedIncidents()
    {
        // Given a not-contacted service with matches with:
        // - two for the same organization
        // - one for another organization (QaState = NotContacted)
        // - one for another organization (QaState = Pending)
        var (notContactedService, deps) = NewNotContactedService();
        var org1Id = Guid.NewGuid();
        var org2Id = Guid.NewGuid();
        await deps.MatchStatRepository.Create(NewMatchStat(org1Id, MatchStatQaState.NotContacted));
        await deps.MatchStatRepository.Create(NewMatchStat(org1Id, MatchStatQaState.NotContacted));
        await deps.MatchStatRepository.Create(NewMatchStat(org2Id, MatchStatQaState.NotContacted));
        await deps.MatchStatRepository.Create(NewMatchStat(org2Id, MatchStatQaState.Pending));

        // When the non-contacted entries are fetched
        var notContactedEntries = (await notContactedService.GetNotContactedEntries()).ToList();

        // Then there should be two not-contacted entries
        Assert.Equal(2, notContactedEntries.Count());

        // Then there should be two open and total entries for org1 and org2
        var org1NotContacted = notContactedEntries.FirstOrDefault(entry => entry.NumTotal == 2);
        Assert.NotNull(org1NotContacted);
        Assert.Equal(org1NotContacted.NumTotal, org1NotContacted.NumOpen);
        var org2NotContacted = notContactedEntries.FirstOrDefault(entry => entry.NumTotal == 1);
        Assert.NotNull(org2NotContacted);
        Assert.Equal(org2NotContacted.NumTotal, org2NotContacted.NumOpen);

        // And when the non-contacted entries are fetched for org1
        var matchStats = await notContactedService.GetNotContactedEntriesByOrganization(org1Id);

        // Then there should be two match stats for org1
        Assert.Equal(2, matchStats.Count());
    }

    [Fact]
    public async Task ShouldDisappearFromOpenIncidentsAfterResolving()
    {
        // Given a not-contacted service with 1 match stat incident
        var (notContactedService, deps) = NewNotContactedService();
        var orgId = Guid.NewGuid();
        await deps.MatchStatRepository.Create(NewMatchStat(orgId, MatchStatQaState.NotContacted));

        // When the the QA incidents are marked as resolved
        Assert.Equal(1, (await notContactedService.GetNotContactedEntries()).First().NumOpen);
        await notContactedService.MarkAllNotContactedAsResolved(orgId);

        // Then there should be no more not-contacted entries
        Assert.Equal(0, (await notContactedService.GetNotContactedEntries()).First().NumOpen);
        Assert.Equal(0, (await notContactedService.GetNotContactedEntriesByOrganization(orgId))
            .Count(item => !item.QaResolved));
    }
}
