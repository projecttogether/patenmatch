using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services;

/// <summary>
/// Provides email sending services
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends information about a successful match to an organization
    /// </summary>
    /// <param name="matchQuery">Successfully matched match query</param>
    /// <param name="organization">Matched organization</param>
    void SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization);
}

// TODO: Remove once there's a working implementation
public class StubEmailService : IEmailService
{
    public void SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
    }
}
