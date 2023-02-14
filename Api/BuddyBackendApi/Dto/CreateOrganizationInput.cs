using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class CreateOrganizationInput
{
    [JsonPropertyName("enabled_newcomer")]
    [Required]
    public bool EnabledNewcomer { get; init; }

    [JsonPropertyName("enabled_locals")]
    [Required]
    public bool EnabledLocals { get; init; }

    [JsonPropertyName("name")]
    [Required]
    public string Name { get; init; } = null!;

    [JsonPropertyName("email")]
    [Required]
    [EmailAddress]
    public string Email { get; init; } = null!;

    [JsonPropertyName("website_url")]
    public string WebsiteUrl { get; init; } = "";

    /// <summary>
    /// Logo data, expected to be base64 encoded webp image
    /// </summary>
    [JsonPropertyName("logo_data")]
    public string? LogoDataBase64 { get; init; }

    [JsonPropertyName("target_groups")]
    [Required]
    public ICollection<TargetGroup> TargetGroups { get; init; } = null!;

    [JsonPropertyName("address")]
    public string? Address { get; init; }

    [JsonPropertyName("max_distance")]
    public double? MaxDistance { get; init; }

    [JsonPropertyName("capacity")]
    [Required]
    public int Capacity { get; init; }

    [JsonPropertyName("info_text")]
    [MaxLength(700)]
    public string InfoText { get; init; } = "";
}
