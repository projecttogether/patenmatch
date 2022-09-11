using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Repositories;

/// <summary>
/// Repository interface for match stats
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
    /// <param name="olderThanDays">Creation date is older than n days (null to ignore)</param>
    /// <returns></returns>
    Task<IEnumerable<MatchStat>> FindByCriteria(MatchStatQaState? state, int? olderThanDays);

    /// <summary>
    /// Updates/persists the given match stat in the database
    /// </summary>
    /// <param name="matchStat">Match stat you want to persist</param>
    /// <returns></returns>
    Task Update(MatchStat matchStat);
}
