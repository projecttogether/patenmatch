using System.Text.Json.Serialization;

namespace BuddyBackendApi.Dto;

public class MatchResultOutput
{
    [JsonPropertyName("organization")]
    public OrganizationOutput? Organization { get; set; }

    [JsonPropertyName("score")]
    public double Score { get; set; }
}
