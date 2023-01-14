using System.Text.Json.Serialization;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Dto;

public class LocalsOrganizationOutput
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("target_groups")]
    public ICollection<TargetGroup>? TargetGroups { get; set; }

   [JsonPropertyName("address")]
    public string? Address { get; set; }

    public static LocalsOrganizationOutput From(Organization organization)
    {
        return new LocalsOrganizationOutput()
        {
            Id = organization.Id.ToString(),
            Name = organization.Name,
            Address = !organization.IsGlobal() ? organization.Address : null,
            TargetGroups = organization.TargetGroups,
        };
    }
}
