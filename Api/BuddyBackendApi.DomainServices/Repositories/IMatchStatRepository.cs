using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Repositories;

/// <summary>
/// Repository interface for match stats
/// </summary>
public interface IMatchStatRepository
{
    /// <summary>
    /// Persists a match stat. Currently only expected to insert a new match stat.
    /// </summary>
    /// <param name="matchStat">Match stat you want to persist</param>
    /// <returns></returns>
    Task PersistMatchStat(MatchStat matchStat);
}
