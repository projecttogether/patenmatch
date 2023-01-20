using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;

namespace BuddyBackendApi.DomainServices.Repositories;

/// <summary>
/// Repository interface for the match stat aggregate
/// </summary>
public interface IMatchStatRepository
{
    /// <summary>
    /// Creates a MatchStat in the database
    /// </summary>
    /// <param name="matchStat">Match stat you want to persist</param>
    /// <returns></returns>
    Task Create(MatchStat matchStat);

    /// <summary>
    /// Finds a match stat by its UUID
    /// </summary>
    /// <param name="id">UUID</param>
    /// <returns></returns>
    Task<MatchStat?> FindById(Guid id);

    /// <summary>
    /// Finds a match stat by the given criteria
    /// </summary>
    /// <param name="state">QA status state (null to ignore)</param>
    /// <param name="olderThanDays">Creation date is older than n days (null to ignore, negative values are ok)</param>
    /// <param name="matchedOrganizationId"></param>
    /// <returns></returns>
    Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? state, int? olderThanDays, Guid? matchedOrganizationId);

    /// <summary>
    /// Updates/persists the given match stat in the database
    /// </summary>
    /// <param name="matchStat">Match stat you want to persist</param>
    /// <returns></returns>
    Task Update(MatchStat matchStat);

    /// <summary>
    /// Finds non-contacted matches grouped by organizations
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<NotContactedEntry>> FindNonContactedEntries();

    /// <summary>
    /// Deletes a match stat
    /// </summary>
    /// <param name="id">ID</param>
    /// <returns></returns>
    Task Delete(Guid id);
}
