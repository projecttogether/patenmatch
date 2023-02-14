using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;

namespace BuddyBackendApi.DomainServices.Tests.Mocks.Mentees;

public class FakeMatchStatRepository : IMatchStatRepository
{
    private readonly ICollection<MatchStat> _matchStats = new List<MatchStat>();

    public Task Create(MatchStat matchStat)
    {
        _matchStats.Add(matchStat);
        return Task.CompletedTask;
    }

    public Task<MatchStat?> FindById(Guid id)
    {
        return Task.FromResult(_matchStats.FirstOrDefault(stat => stat.Id == id));
    }

    public Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? state, int? olderThanDays,
        Guid? matchedOrganizationId)
    {
        var result = _matchStats.AsQueryable();

        if (state.HasValue)
            result = result.Where(matchStat => matchStat.QaState == state);

        if (olderThanDays.HasValue)
        {
            result = result.Where(matchStat =>
                (DateTime.UtcNow - matchStat.CreatedAt).Days >= olderThanDays);
        }

        if (matchedOrganizationId != null)
            result = result.Where(matchStat => matchStat.MatchedOrganizationId == matchedOrganizationId);

        return Task.FromResult<IEnumerable<MatchStat>>(result.ToList());
    }

    public Task Update(MatchStat matchStat)
    {
        // The entity is modified in-place
        return Task.CompletedTask;
    }

    public Task<IEnumerable<NotContactedEntry>> FindNonContactedEntries()
    {
        var result = _matchStats
            .Where(matchStat => matchStat.QaState == MatchStatQaState.NotContacted)
            .GroupBy(res => res.MatchedOrganizationId)
            .Select(group => new NotContactedEntry()
            {
                LastMatchDate = group.OrderByDescending(matchStat => matchStat.CreatedAt).First().CreatedAt,
                NumTotal = group.Count(),
                NumOpen = group.Count(matchStat => !matchStat.QaResolved),
                Organization = OrganizationTestDataBuilder.Any(),
            })
            .OrderByDescending(entry => entry.NumOpen);

        return Task.FromResult<IEnumerable<NotContactedEntry>>(result.ToList());
    }

    public async Task Delete(Guid id)
    {
        var matchStat = await FindById(id);
        if (matchStat != null)
            _matchStats.Remove(matchStat);
    }

    public Task<IEnumerable<MatchStat>> FindAll()
    {
        return Task.FromResult<IEnumerable<MatchStat>>(_matchStats);
    }
}
