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
    public string Email { get; set; } = null!;

    [JsonPropertyName("location")]
    public GeoPositionInput? Location { get; set; } // TODO: Rename?

    [JsonPropertyName("address")]
    public string? Address { get; set; } // TODO: Rename?

    [JsonPropertyName("purpose")]
    [Required]
    public Purpose Purpose { get; set; }

    [JsonPropertyName("language")]
    public string? Language { get; set; }
}
