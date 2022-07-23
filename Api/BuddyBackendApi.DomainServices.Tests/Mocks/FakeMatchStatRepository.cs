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

    public Task<IEnumerable<MatchStat>> FindAll()
    {
        return Task.FromResult<IEnumerable<MatchStat>>(_matchStats);
    }
}
