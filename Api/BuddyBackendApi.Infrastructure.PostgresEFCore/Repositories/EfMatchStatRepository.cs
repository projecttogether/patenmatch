using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.Infrastructure.PostgresEFCore;

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Repositories;

public class EfMatchStatRepository : IMatchStatRepository
{
    private readonly EfContext _context;

    public EfMatchStatRepository(EfContext context)
    {
        _context = context;
    }

    public Task Create(MatchStat matchStat)
    {
        _context.MatchStats.Add(matchStat);
        return _context.SaveChangesAsync();
    }
}
