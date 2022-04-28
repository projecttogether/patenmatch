using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Repositories;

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
    /// <returns></returns>
    Organization CreateOrganization(string name, string email, ICollection<Purpose> providedPurposes,
        GeoPosition location, int capacity);

    /// <summary>
    /// Reads all organizations from the database
    /// </summary>
    /// <returns></returns>
    IEnumerable<Organization> FindAll();

    /// <summary>
    /// Updates an existing organization that is identified by `changedOrganization.Id`
    /// </summary>
    /// <param name="changedOrganization">New organization data</param>
    void UpdateOrganization(Organization changedOrganization);

    /// <summary>
    /// Deletes an organization
    /// </summary>
    /// <param name="organization"></param>
    void DeleteOrganization(Organization organization);
}
