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
    [Required]
    public GeoPositionInput Location { get; set; } = null!;

    [JsonPropertyName("purpose")]
    [Required]
    public Purpose Purpose { get; set; }
}
