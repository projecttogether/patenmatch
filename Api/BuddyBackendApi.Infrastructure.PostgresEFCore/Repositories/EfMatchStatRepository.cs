using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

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

    public Task<MatchStat?> FindById(Guid id)
    {
        return _context.MatchStats.FindAsync(id).AsTask();
    }
}
