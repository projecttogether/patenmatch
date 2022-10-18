using System.Text.Json.Serialization;

namespace BuddyBackendApi.Dto;

public class CreateMatchStatInput
{
    [JsonPropertyName("first_name")]
    public string FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public string LastName { get; init; }

    [JsonPropertyName("email")]
    public string Email { get; init; }

    [JsonPropertyName("matched_organization_id")]
    public Guid? MatchedOrganizationId { get; init; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; init; }
}
