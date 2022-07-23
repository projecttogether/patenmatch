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
}
