using System.Text.Json.Serialization;

namespace BuddyBackendApi.Dto;

public class MatchOutput
{
    [JsonPropertyName("match_found")]
    public bool MatchFound { get; set; }
}
