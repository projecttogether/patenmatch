using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class QaProcessStatsOutput
{
    [JsonPropertyName("num_emails_sent")]
    public int NumEmailsSent { get; init; }

    [JsonPropertyName("num_processed")]
    public int NumProcessed { get; init; }
}
