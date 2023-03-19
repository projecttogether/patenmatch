using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class MatchStatOutput
{
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("qa_resolved")]
    public bool QaResolved { get; set; }
}
