using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class CreateOrganizationInput
{
    [JsonPropertyName("enabled")]
    [Required]
    public bool Enabled { get; set; }

    [JsonPropertyName("name")]
    [Required]
    public string Name { get; set; } = null!;

    [JsonPropertyName("email")]
    [Required]
    public string Email { get; set; } = null!;

    [JsonPropertyName("target_groups")]
    [Required]
    public ICollection<TargetGroup> TargetGroups { get; set; } = null!;

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("max_distance")]
    public double? MaxDistance { get; set; }

    [JsonPropertyName("capacity")]
    [Required]
    public int Capacity { get; set; }
}
