using Amazon.DynamoDBv2.DataModel;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;

namespace BuddyBackendApi.Infrastructure.AWS.Repositories;

[DynamoDBTable("MatchStat")]
internal class DynamoMatchStat
{
    [DynamoDBHashKey]
    public string? Id { get; set; }

    [DynamoDBProperty]
    public DateTime CreatedAt { get; set; }

    [DynamoDBProperty]
    public DateTime UpdatedAt { get; set; }

    [DynamoDBProperty]
    public string FirstName { get; set; } = "";

    [DynamoDBProperty]
    public string LastName { get; init; } = "";

    [DynamoDBProperty]
    public string Email { get; set; } = "";

    [DynamoDBProperty]
    public double Latitude { get; set; }

    [DynamoDBProperty]
    public double Longitude { get; set; }

    [DynamoDBProperty]
    public TargetGroup TargetGroup { get; set; }

    [DynamoDBProperty]
    public string IntegrationName { get; init; } = "";

    [DynamoDBProperty]
    public string IntegrationUrl { get; init; } = "";

    [DynamoDBProperty]
    public string? MatchedOrganizationId { get; set; }
}

public class AwsDynamoDbMatchStatRepository : IMatchStatRepository
{
    private readonly DynamoDbContext _context;

    public AwsDynamoDbMatchStatRepository(DynamoDbContext context)
    {
        _context = context;
    }

    public async Task Create(MatchStat matchStat)
    {
        var dynamoMatchStat = new DynamoMatchStat
        {
            Id = matchStat.Id.ToString(),
            CreatedAt = matchStat.CreatedAt,
            UpdatedAt = matchStat.UpdatedAt,
            FirstName = matchStat.FirstName,
            LastName = matchStat.LastName,
            Email = matchStat.Email,
            Latitude = matchStat.Location.Latitude,
            Longitude = matchStat.Location.Longitude,
            TargetGroup = matchStat.TargetGroup,
            IntegrationName = matchStat.IntegrationName,
            IntegrationUrl = matchStat.IntegrationUrl,
            MatchedOrganizationId = matchStat.MatchedOrganizationId.ToString(),
        };

        await _context.DbContext.SaveAsync(dynamoMatchStat);
    }

    public Task<MatchStat?> FindById(Guid id)
    {
        throw new NotImplementedException();
    }
}
