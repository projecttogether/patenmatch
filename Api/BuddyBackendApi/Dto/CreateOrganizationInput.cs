using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class CreateOrganizationInput
{
    [JsonPropertyName("name")]
    [Required]
    public string Name { get; set; }

    [JsonPropertyName("email")]
    [Required]
    public string EMail { get; set; }

    [JsonPropertyName("provided_purposes")]
    [Required]
    public ICollection<Purpose> ProvidedPurposes { get; set; }

    [JsonPropertyName("location")]
    [Required]
    public GeoPosition Location { get; set; }

    [JsonPropertyName("capacity")]
    [Required]
    public int Capacity { get; set; }
}
