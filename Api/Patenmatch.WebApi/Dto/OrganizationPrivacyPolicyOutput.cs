using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class OrganizationPrivacyPolicyOutput
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
