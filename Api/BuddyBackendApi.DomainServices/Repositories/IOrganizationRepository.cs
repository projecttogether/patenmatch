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
    Task PersistOrganization(Organization organization);

    /// <summary>
    /// Reads all organizations from the database
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<Organization>> FindAll();

    /// <summary>
    /// Reads all organizations from the database that fulfill the given mandatory criteria
    /// </summary>
    /// <param name="userLocation">Location of the user</param>
    /// <param name="purpose">Requested purpose</param>
    /// <returns></returns>
    Task<IEnumerable<Organization>> FindByMandatoryCriteria(GeoPosition userLocation, Purpose purpose);

    /// <summary>
    /// Finds an organization by its ID
    /// </summary>
    /// <param name="id">Organization ID</param>
    /// <returns>Organization or null if not exists</returns>
    Task<Organization?> FindById(string id);

    /// <summary>
    /// Deletes an organization
    /// </summary>
    /// <param name="id"></param>
    Task DeleteOrganization(string id);
}
