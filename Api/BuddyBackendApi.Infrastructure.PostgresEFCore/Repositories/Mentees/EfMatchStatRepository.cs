using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories.Mentees;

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

    public Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? status, int? olderThanDays,
        Guid? matchedOrganizationId)
    {
        var result = _context.MatchStats.AsQueryable();

        if (status.HasValue)
            result = result.Where(matchStat => matchStat.QaState == status);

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
        _context.MatchStats.Attach(matchStat);
        return _context.SaveChangesAsync();
    }

    public Task<IEnumerable<NotContactedEntry>> FindNonContactedEntries()
    {
        var result = _context.MatchStats
            .Where(matchStat => matchStat.QaState == MatchStatQaState.NotContacted)
            .Join(_context.Organizations, stat => stat.MatchedOrganizationId, org => org.Id,
                (stat, org) => new { stat, org })
            .GroupBy(res => res.stat.MatchedOrganizationId)
            .Select(group => new NotContactedEntry()
            {
                LastMatchDate = group.OrderByDescending(matchStat => matchStat.stat.CreatedAt).First().stat.CreatedAt,
                NumTotal = group.Count(),
                NumOpen = group.Count(matchStat => !matchStat.stat.QaResolved),
                Organization = group.First().org,
            })
            .OrderByDescending(entry => entry.NumOpen);

        return Task.FromResult<IEnumerable<NotContactedEntry>>(result.ToList());
    }

    public async Task Delete(Guid id)
    {
        var matchStat = await FindById(id);
        if (matchStat != null)
        {
            _context.MatchStats.Remove(matchStat);
            await _context.SaveChangesAsync();
        }
    }
}
