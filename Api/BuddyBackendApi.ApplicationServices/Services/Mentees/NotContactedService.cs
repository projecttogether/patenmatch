using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.ApplicationServices.Services.Mentees;

public class NotContactedService
{
    private readonly IMatchStatRepository _matchStatRepository;

    private const int MaxShowNotContactedEntriesDays = 6 * 30; // approx 6 months

    public NotContactedService(IMatchStatRepository matchStatRepository)
    {
        _matchStatRepository = matchStatRepository;
    }

    /// <summary>
    /// Returns the non-contacted entries in the list
    /// </summary>
    /// <returns></returns>
    public Task<IEnumerable<NotContactedEntry>> GetNotContactedEntries()
    {
        return _matchStatRepository.FindNonContactedEntries();
    }

    /// <summary>
    /// Returns the non-contacted entries by their organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns></returns>
    public Task<IEnumerable<MatchStat>> GetNotContactedEntriesByOrganization(Guid organizationId)
    {
        return _matchStatRepository.FindByCriteria(MatchStatQaState.NotContacted, -MaxShowNotContactedEntriesDays,
            organizationId);
    }

    /// <summary>
    /// Marks all non-contacted entries as resolved for an organization
    /// </summary>
    /// <param name="organizationId"></param>
    public async Task MarkAllNotContactedAsResolved(Guid organizationId)
    {
        var entries = await _matchStatRepository.FindByCriteria(MatchStatQaState.NotContacted,
            null, organizationId);

        foreach (var entry in entries)
        {
            entry.MarkAsQaResolved();
            await _matchStatRepository.Update(entry);
        }
    }
}
