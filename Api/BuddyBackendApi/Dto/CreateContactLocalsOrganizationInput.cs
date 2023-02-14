using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class CreateContactLocalsOrganizationInput
{
    [JsonPropertyName("organization_id")]
    [Required]
    public Guid OrganizationId { get; init; }

    [JsonPropertyName("first_name")]
    [Required]
    [MinLength(2)]
    [MaxLength(30)]
    public string FirstName { get; init; }= null!;

    [JsonPropertyName("last_name")]
    [Required]
    [MinLength(2)]
    [MaxLength(30)]
    public string LastName { get; init; }= null!;

    [JsonPropertyName("email")]
    [Required]
    [EmailAddress]
    [MinLength(2)]
    [MaxLength(70)]
    public string Email { get; init; } = null!;

    [JsonPropertyName("zip_code")]
    [Required]
    public int ZipCode { get; init; }

    [JsonPropertyName("spoken_languages")]
    [Required]
    [MinLength(0)]
    [MaxLength(50)]
    public string SpokenLanguages { get; init; } = null!;

    [JsonPropertyName("language")]
    [MinLength(2)]
    [MaxLength(2)]
    public string? Language { get; init; }

    [JsonPropertyName("target_groups")]
    [Required]
    public IEnumerable<TargetGroup> TargetGroups { get; init; } = null!;

    [JsonPropertyName("captcha_token")]
    [Required]
    public string CaptchaToken { get; init; } = null!;
}
