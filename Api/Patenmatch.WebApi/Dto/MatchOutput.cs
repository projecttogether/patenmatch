using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class MatchOutput
{
    [JsonPropertyName("match_found")]
    public bool MatchFound { get; set; }
}
