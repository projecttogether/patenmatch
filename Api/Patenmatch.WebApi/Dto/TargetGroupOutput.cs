using System.Text.Json.Serialization;
using Patenmatch.Domain.Model;

namespace Patenmatch.WebApi.Dto;

public class TargetGroupOutput
{
    [JsonPropertyName("id")]
    public TargetGroup Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }
}
