using BuddyBackendApi.DomainModel.Locals;

namespace BuddyBackendApi.DomainServices.Repositories.Locals;

/// <summary>
/// Repository for the ContactOrganizationStat aggregate
/// </summary>
public interface IContactOrganizationStatRepository
{
    /// <summary>
    /// Persists a new entity
    /// </summary>
    /// <param name="stat"></param>
    /// <returns></returns>
    Task Create(ContactOrganizationStat stat);
}
