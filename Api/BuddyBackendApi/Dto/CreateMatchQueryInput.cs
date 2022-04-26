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
    public string FirstName { get; set; }

    [JsonPropertyName("last_name")]
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string LastName { get; set; }

    [JsonPropertyName("geo_position")]
    public GeoPositionInput? Position { get; set; }

    [JsonPropertyName("purpose")]
    [Required]
    public Purpose Purpose { get; set; }
}
