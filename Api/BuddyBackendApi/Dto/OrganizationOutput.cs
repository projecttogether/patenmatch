using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class OrganizationOutput
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("target_groups")]
    public ICollection<TargetGroup>? TargetGroups { get; set; }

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
            Id = organization.Id.ToString(),
            Enabled = organization.Enabled,
            Name = organization.Name,
            Email = organization.Email,
            Location = !organization.IsGlobal() ? organization.Location : null,
            Address = !organization.IsGlobal() ? organization.Address : null,
            MaxDistance = !organization.IsGlobal() ? organization.MaxDistanceKm : null,
            TargetGroups = organization.TargetGroups,
            Capacity = organization.Capacity,
        };
    }
}
