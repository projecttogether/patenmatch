using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.Infrastructure.AWS.Repositories;

[DynamoDBTable("Organization")]
internal class DynamoOrganization
{
    [DynamoDBHashKey]
    public string? Id { get; set; }

    [DynamoDBProperty]
    public DateTime CreatedAt { get; set; }

    [DynamoDBProperty]
    public DateTime UpdatedAt { get; set; }

    [DynamoDBProperty]
    public string Name { get; set; } = "";

    [DynamoDBProperty]
    public string Email { get; set; } = "";

    [DynamoDBProperty]
    public List<TargetGroup> TargetGroups { get; set; } = new();

    [DynamoDBProperty]
    public double Latitude { get; set; }

    [DynamoDBProperty]
    public double Longitude { get; set; }

    [DynamoDBProperty]
    public string Address { get; set; } = "";

    [DynamoDBProperty]
    public double MaxDistanceKm { get; set; }

    [DynamoDBProperty]
    public int Capacity { get; set; }
}

public class AwsDynamoDbOrganizationRepository : IOrganizationRepository
{
    private readonly DynamoDbContext _context;

    public AwsDynamoDbOrganizationRepository(DynamoDbContext context)
    {
        _context = context;
    }

    public async Task PersistOrganization(Organization organization)
    {
        organization.UpdatedAt = DateTime.UtcNow;

        DynamoOrganization? dynamoOrg = null;
        if (organization.Id != null)
            dynamoOrg = await _context.DbContext.LoadAsync<DynamoOrganization>(organization.Id);

        dynamoOrg ??= new DynamoOrganization();
        organization.Id ??= Guid.NewGuid().ToString();

        dynamoOrg.Id = organization.Id;
        if (organization.Id == null)
            dynamoOrg.CreatedAt = organization.CreatedAt;
        dynamoOrg.UpdatedAt = organization.UpdatedAt;
        dynamoOrg.Name = organization.Name;
        dynamoOrg.Email = organization.Email;
        dynamoOrg.TargetGroups = organization.TargetGroups.ToList();
        dynamoOrg.Latitude = organization.Location.Latitude;
        dynamoOrg.Longitude = organization.Location.Longitude;
        dynamoOrg.Address = organization.Address;
        dynamoOrg.MaxDistanceKm = organization.MaxDistanceKm;
        dynamoOrg.Capacity = organization.Capacity;

        await _context.DbContext.SaveAsync(dynamoOrg);
    }

    public async Task<IEnumerable<Organization>> FindAll()
    {
        var organizations = await _context.DbContext
            .ScanAsync<DynamoOrganization>(Array.Empty<ScanCondition>())
            .GetRemainingAsync();

        return organizations.Select(MapToOrganization);
    }

    public async Task<IEnumerable<Organization>> FindByMandatoryCriteria(GeoPosition userLocation, TargetGroup targetGroup)
    {
        var conditions = new List<ScanCondition>
        {
            new("TargetGroups", ScanOperator.Contains, targetGroup)
        };

        var organizations = await _context.DbContext
            .ScanAsync<DynamoOrganization>(conditions)
            .GetRemainingAsync();

        return organizations
            .Select(MapToOrganization)
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm);;
    }

    public async Task<Organization?> FindById(string id)
    {
        var dynamoOrg = await _context.DbContext.LoadAsync<DynamoOrganization>(id);
        if (dynamoOrg == null)
            return null;

        return MapToOrganization(dynamoOrg);
    }

    public async Task DeleteOrganization(string id)
    {
        await _context.DbContext.DeleteAsync<DynamoOrganization>(id);
    }

    private static Organization MapToOrganization(DynamoOrganization dynamoOrg)
    {
        return new Organization(dynamoOrg.Name, dynamoOrg.Email,
            dynamoOrg.TargetGroups, new GeoPosition(dynamoOrg.Latitude, dynamoOrg.Longitude), dynamoOrg.Address,
            dynamoOrg.MaxDistanceKm, dynamoOrg.Capacity)
        {
            Id = dynamoOrg.Id,
            CreatedAt = dynamoOrg.CreatedAt,
            UpdatedAt = dynamoOrg.UpdatedAt,
        };
    }
}
