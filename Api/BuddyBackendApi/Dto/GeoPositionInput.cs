using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BuddyBackendApi.Dto;

public class GeoPositionInput
{
    [JsonPropertyName("latitude")]
    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }
}
