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

    public Task Create(Organization organization)
    {
        return Update(organization);
    }

    public async Task Update(Organization organization)
    {
        var dynamoOrg = new DynamoOrganization()
        {
            Id = organization.Id.ToString(),
            CreatedAt = organization.CreatedAt,
            UpdatedAt = organization.UpdatedAt,
            Name = organization.Name,
            Email = organization.Email,
            TargetGroups = organization.TargetGroups.ToList(),
            Latitude = organization.Location.Latitude,
            Longitude = organization.Location.Longitude,
            Address = organization.Address,
            MaxDistanceKm = organization.MaxDistanceKm,
            Capacity = organization.Capacity,
        };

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

    public async Task<Organization?> FindById(Guid id)
    {
        var dynamoOrg = await _context.DbContext.LoadAsync<DynamoOrganization>(id.ToString());
        if (dynamoOrg == null)
            return null;

        return MapToOrganization(dynamoOrg);
    }

    public async Task DeleteOrganization(Guid id)
    {
        await _context.DbContext.DeleteAsync<DynamoOrganization>(id.ToString());
    }

    private static Organization MapToOrganization(DynamoOrganization dynamoOrg)
    {
        return new Organization(dynamoOrg.Name, dynamoOrg.Email,
            dynamoOrg.TargetGroups, new GeoPosition(dynamoOrg.Latitude, dynamoOrg.Longitude), dynamoOrg.Address,
            dynamoOrg.MaxDistanceKm, dynamoOrg.Capacity)
        {
            Id = Guid.Parse(dynamoOrg.Id ?? throw new InvalidOperationException()),
            CreatedAt = dynamoOrg.CreatedAt,
            UpdatedAt = dynamoOrg.UpdatedAt,
        };
    }
}
