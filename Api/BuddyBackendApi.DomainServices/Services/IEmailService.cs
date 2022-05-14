using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.Services;

/// <summary>
/// Provides email sending services
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends a match query confirmation email to a user with a token
    /// </summary>
    /// <param name="token">Token that contains the encoded MatchQuery</param>
    /// <param name="matchQuery">Match query for setting up the email</param>
    void SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery);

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
    public void SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery)
    {
        Console.WriteLine($"SendMatchQueryConfirmationToUser({token}) --> {matchQuery.Email}");
    }

    public void SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        Console.WriteLine($"SendMatchQueryConfirmationToUser({matchQuery.Email}) --> {organization.Email}");
    }
}
