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

    public async Task PersistMatchStat(MatchStat matchStat)
    {
        await _context.MatchStatCollection.InsertOneAsync(matchStat);
    }
}
