using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class CreateOrganizationInput
{
    [JsonPropertyName("name")]
    [Required]
    public string Name { get; set; } = null!;

    [JsonPropertyName("email")]
    [Required]
    public string Email { get; set; } = null!;

    [JsonPropertyName("provided_purposes")]
    [Required]
    public ICollection<Purpose> ProvidedPurposes { get; set; } = null!;

    [JsonPropertyName("location")]
    [Required]
    public GeoPosition Location { get; set; } = null!;

    [JsonPropertyName("max_distance")]
    [Required]
    public double MaxDistance { get; set; }

    [JsonPropertyName("capacity")]
    [Required]
    public int Capacity { get; set; }
}
