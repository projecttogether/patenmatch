using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class CreateMatchQueryInput
{
    [JsonPropertyName("first_name")]
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [JsonPropertyName("last_name")]
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string LastName { get; set; } = null!;

    [JsonPropertyName("email")]
    [Required]
    [EmailAddress]
    [MinLength(2)]
    [MaxLength(70)]
    public string Email { get; set; } = null!;

    [JsonPropertyName("geo_position")]
    public GeoPositionInput? GeoPosition { get; set; }

    [JsonPropertyName("postal_address")]
    [MinLength(2)]
    [MaxLength(50)]
    public string? PostalAddress { get; set; }

    [JsonPropertyName("target_group")]
    [Required]
    public TargetGroup TargetGroup { get; set; }

    [JsonPropertyName("language")]
    public string? Language { get; set; }

    [JsonPropertyName("integration_name")]
    [Required]
    [MinLength(2)]
    [MaxLength(20)]
    public string IntegrationName { get; set; } = null!;

    [JsonPropertyName("integration_url")]
    [Required]
    [MinLength(10)]
    [MaxLength(80)]
    public string IntegrationUrl { get; set; } = null!;

    [JsonPropertyName("accept_privacy_policy")]
    [Required]
    public bool AcceptPrivacyPolicy { get; set; }
}
