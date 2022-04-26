using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BuddyBackendApi.Dto;

public class GeoPositionInput
{
    [JsonPropertyName("longitude")]
    [Required]
    public double Longitude { get; set; }

    [JsonPropertyName("latitude")]
    [Required]
    public double Latitude { get; set; }
}
