using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class NotContactedEntryOutput
{
    [JsonPropertyName("last_match_date")]
    public DateTime LastMatchDate { get; set; }

    [JsonPropertyName("num_open")]
    public int NumOpen { get; set; }

    [JsonPropertyName("num_total")]
    public int NumTotal { get; set; }

    [JsonPropertyName("organization_id")]
    public Guid? OrganizationId { get; set; }

    [JsonPropertyName("organization_name")]
    public string? OrganizationName { get; set; }
}
