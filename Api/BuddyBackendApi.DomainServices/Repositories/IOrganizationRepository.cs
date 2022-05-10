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
    /// Creates a new organization
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="providedPurposes"></param>
    /// <param name="location"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    Task<Organization> CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, string address, double maxDistanceKm, int capacity);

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
    /// Updates an existing organization that is identified by `changedOrganization.Id`
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="providedPurposes"></param>
    /// <param name="location"></param>
    /// <param name="address"></param>
    /// <param name="maxDistanceKm"></param>
    /// <param name="capacity"></param>
    Task<Organization> UpdateOrganization(string id, string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, string address, double maxDistanceKm, int capacity);

    /// <summary>
    /// Deletes an organization
    /// </summary>
    /// <param name="id"></param>
    Task DeleteOrganization(string id);
}
