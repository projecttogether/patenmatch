using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.Infrastructure.MongoDB.Repositories;

public class MongoDbMatchStatRepository : IMatchStatRepository
{
    private readonly MongoContext _context;

    public MongoDbMatchStatRepository(MongoContext context)
    {
        _context = context;
    }

    public async Task Create(MatchStat matchStat)
    {
        await _context.MatchStatCollection.InsertOneAsync(matchStat);
    }

    public Task<MatchStat?> FindById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? state, int? olderThanDays)
    {
        throw new NotImplementedException();
    }

    public Task Update(MatchStat matchStat)
    {
        throw new NotImplementedException();
    }
}
