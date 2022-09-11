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

    public Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? status, int? olderThanDays)
    {
        var result = _context.MatchStats.AsQueryable();

        if (status.HasValue)
            result = result.Where(matchStat => matchStat.QaState == status);

        if (olderThanDays.HasValue)
        {
            result = result.Where(matchStat =>
                (DateTime.UtcNow - matchStat.CreatedAt).Days >= olderThanDays);
        }

        return Task.FromResult<IEnumerable<MatchStat>>(result.ToList());
    }

    public Task Update(MatchStat matchStat)
    {
        _context.MatchStats.Attach(matchStat);
        return _context.SaveChangesAsync();
    }
}
