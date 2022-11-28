using System.Text.Json.Serialization;

namespace BuddyBackendApi.Dto;

public class OrganizationPrivacyPolicyOutput
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
