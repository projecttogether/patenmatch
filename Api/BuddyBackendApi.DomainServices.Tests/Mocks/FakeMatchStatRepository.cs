using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.DomainServices.Tests.Mocks;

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

    public Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? state, int? olderThanDays)
    {
        var result = _matchStats.AsQueryable();

        if (state.HasValue)
            result = result.Where(matchStat => matchStat.QaState == state);

        if (olderThanDays.HasValue)
        {
            result = result.Where(matchStat =>
                (DateTime.UtcNow - matchStat.CreatedAt).Days >= olderThanDays);
        }

        return Task.FromResult<IEnumerable<MatchStat>>(result.ToList());
    }

    public Task Update(MatchStat matchStat)
    {
        // The entity is modified in-place
        return Task.CompletedTask;
    }

    public Task<IEnumerable<MatchStat>> FindAll()
    {
        return Task.FromResult<IEnumerable<MatchStat>>(_matchStats);
    }
}
