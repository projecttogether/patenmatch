using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.DomainServices.ApplicationServices;

public class EmailConfig
{
    public string FromAddress { get; set; } = null!;
}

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
    Task SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery);

    /// <summary>
    /// Sends information about a successful match to an organization
    /// </summary>
    /// <param name="matchQuery">Successfully matched match query</param>
    /// <param name="organization">Matched organization</param>
    Task SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization);
}

// TODO: Move this to a different place
public class StubEmailService : IEmailService
{
    public class LastEmailT
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("recipient")]
        public string? Recipient { get; set; }

        [JsonPropertyName("data")]
        public object? Data { get; set; }
    }

    public LastEmailT? LastEmail { get; set; }

    public Task SendMatchQueryConfirmationToUser(string token, MatchQuery matchQuery)
    {
        Console.WriteLine($"SendMatchQueryConfirmationToUser({token}) --> {matchQuery.Email} (lang: {matchQuery.Language})");

        LastEmail = new LastEmailT()
        {
            Type = "confirm-match-query",
            Recipient = matchQuery.Email,
            Data = token,
        };

        return Task.CompletedTask;
    }

    public Task SendMatchResultToOrganization(MatchQuery matchQuery, Organization organization)
    {
        Console.WriteLine($"SendMatchResultToOrganization({matchQuery.Email}) --> {organization.Email} (lang: {matchQuery.Language})");

        LastEmail = new LastEmailT()
        {
            Type = "match-result",
            Recipient = organization.Email,
            Data = matchQuery.Email,
        };

        return Task.CompletedTask;
    }
}
