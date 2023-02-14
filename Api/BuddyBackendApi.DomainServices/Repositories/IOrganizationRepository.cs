using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Repositories;

/// <summary>
/// Thrown to indicate that an organization has not been found
/// </summary>
public class OrganizationNotFoundException : Exception
{
}

/// <summary>
/// Abstracts access to the database
/// </summary>
public interface IOrganizationRepository
{
    /// <summary>
    /// Creates an Organization entity in the database
    /// </summary>
    /// <param name="organization"></param>
    /// <returns></returns>
    Task Create(Organization organization);

    /// <summary>
    /// Updates an Organization entity in the database
    /// </summary>
    /// <param name="organization"></param>
    /// <returns></returns>
    Task Update(Organization organization);

    /// <summary>
    /// Reads all organizations from the database
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<Organization>> FindAll();

    /// <summary>
    /// Reads all organizations from the database that fulfill the given mandatory criteria
    /// </summary>
    /// <param name="enabledNewcomer">Whether the organization is enabled for newcomer</param>
    /// <param name="enabledLocals">Whether the organization is enabled for locals</param>
    /// <param name="userLocation">Location of the user</param>
    /// <param name="targetGroups"></param>
    /// <returns></returns>
    Task<IEnumerable<Organization>> FindByMandatoryCriteria(bool? enabledNewcomer, bool? enabledLocals,
        GeoPosition userLocation, IEnumerable<TargetGroup> targetGroups);

    /// <summary>
    /// Finds an organization by its ID
    /// </summary>
    /// <param name="id">Organization ID</param>
    /// <returns>Organization or null if not exists</returns>
    Task<Organization?> FindById(Guid id);

    /// <summary>
    /// Deletes an organization
    /// </summary>
    /// <param name="id"></param>
    Task DeleteOrganization(Guid id);
}
