using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class OrganizationOutput
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("email")]
    public string EMail { get; set; }

    [JsonPropertyName("provided_purposes")]
    public ICollection<Purpose> ProvidedPurposes { get; set; }

    [JsonPropertyName("location")]
    public GeoPosition Location { get; set; }

    [JsonPropertyName("capacity")]
    public int Capacity { get; set; }
}
