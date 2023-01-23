using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class LocalsOrganizationOutput
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("target_groups")]
    public ICollection<TargetGroup>? TargetGroups { get; init; }

   [JsonPropertyName("address")]
    public string? Address { get; init; }

    [JsonPropertyName("logo_url")]
    public string? LogoUrl { get; init; }

    [JsonPropertyName("website_url")]
    public string? WebsiteUrl { get; init; }

    [JsonPropertyName("info_text")]
    public string? InfoText { get; init; }

    public static LocalsOrganizationOutput From(Organization organization, string? logoUrl)
    {
        return new LocalsOrganizationOutput()
        {
            Id = organization.Id.ToString(),
            Name = organization.Name,
            Address = !organization.IsGlobal() ? organization.Address : null,
            TargetGroups = organization.TargetGroups,
            LogoUrl = logoUrl,
            WebsiteUrl = organization.WebsiteUrl,
            InfoText = organization.InfoText,
        };
    }
}
