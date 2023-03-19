using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class MatchResultOutput
{
    [JsonPropertyName("organization")]
    public OrganizationOutput? Organization { get; set; }

    [JsonPropertyName("score")]
    public double Score { get; set; }
}
