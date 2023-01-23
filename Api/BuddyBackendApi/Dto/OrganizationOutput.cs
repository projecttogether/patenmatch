using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class OrganizationOutput
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("enabled_newcomer")]
    public bool EnabledNewcomer { get; set; }

    [JsonPropertyName("enabled_locals")]
    public bool EnabledLocals { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("website_url")]
    public string? WebsiteUrl { get; set; }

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

    [JsonPropertyName("info_text")]
    public string? InfoText { get; set; }

    [JsonPropertyName("logo_url")]
    public string? LogoUrl { get; init; }

    public static OrganizationOutput From(Organization organization, string? logoUrl = null)
    {
        return new OrganizationOutput()
        {
            Id = organization.Id.ToString(),
            EnabledNewcomer = organization.EnabledNewcomer,
            EnabledLocals = organization.EnabledLocals,
            Name = organization.Name,
            Email = organization.Email,
            WebsiteUrl = organization.WebsiteUrl,
            Location = !organization.IsGlobal() ? organization.Location : null,
            Address = !organization.IsGlobal() ? organization.Address : null,
            MaxDistance = !organization.IsGlobal() ? organization.MaxDistanceKm : null,
            TargetGroups = organization.TargetGroups,
            Capacity = organization.Capacity,
            InfoText = organization.InfoText,
            LogoUrl = logoUrl,
        };
    }
}
