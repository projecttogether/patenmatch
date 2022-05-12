using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class OrganizationOutput
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("provided_purposes")]
    public ICollection<Purpose>? ProvidedPurposes { get; set; }

    [JsonPropertyName("location")]
    public GeoPosition? Location { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("max_distance")]
    public double? MaxDistance { get; set; }

    [JsonPropertyName("capacity")]
    public int Capacity { get; set; }

    public static OrganizationOutput From(Organization organization)
    {
        return new OrganizationOutput()
        {
            Id = organization.Id,
            Name = organization.Name,
            Email = organization.Email,
            Location = !organization.IsGlobal() ? organization.Location : null,
            Address = !organization.IsGlobal() ? organization.Address : null,
            MaxDistance = !organization.IsGlobal() ? organization.MaxDistanceKm : null,
            ProvidedPurposes = organization.ProvidedPurposes,
            Capacity = organization.Capacity,
        };
    }
}
