using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Patenmatch.WebApi.Dto;

public class CreateMatchStatInput
{
    [JsonPropertyName("first_name")]
    [Required]
    public string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    [Required]
    public string? LastName { get; init; }

    [JsonPropertyName("email")]
    [Required]
    public string? Email { get; init; }

    [JsonPropertyName("matched_organization_id")]
    public Guid? MatchedOrganizationId { get; init; }

    [JsonPropertyName("created_at")]
    [Required]
    public DateTime? CreatedAt { get; init; }
}
