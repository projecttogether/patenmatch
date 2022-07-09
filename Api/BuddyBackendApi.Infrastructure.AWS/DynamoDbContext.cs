using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;

namespace BuddyBackendApi.Infrastructure.AWS;

public class AwsConfig
{
    public string AccessKeyId { get; set; } = null!;
    public string SecretAccessKey { get; set; } = null!;
    public string? Region { get; set; }
    public string? DynamoDbDevServiceUrl { get; set; }
    public string ProjectPrefix { get; set; } = null!;
}

public sealed class DynamoDbContext : IDisposable
{
    private readonly AmazonDynamoDBClient _client;

    public AmazonDynamoDBClient Client => _client;

    public DynamoDBContext DbContext { get; init; }

    public DynamoDbContext(AwsConfig config)
    {
        if (string.IsNullOrEmpty(config.Region))
        {
            _client = new AmazonDynamoDBClient(new BasicAWSCredentials(config.AccessKeyId, config.SecretAccessKey), new AmazonDynamoDBConfig()
            {
                ServiceURL = config.DynamoDbDevServiceUrl,
                AuthenticationRegion = config.Region,
            });
        }
        else
        {
            _client = new AmazonDynamoDBClient(RegionEndpoint.GetBySystemName(config.Region));
        }

        DbContext = new DynamoDBContext(_client);
    }

    public void Dispose()
    {
        DbContext.Dispose();
        _client.Dispose();
    }

    public async Task InitTables()
    {
        try
        {
            await _client.CreateTableAsync("Organization", new List<KeySchemaElement>()
            {
                new("Id", KeyType.HASH)
            }, new List<AttributeDefinition>() {
                new("Id", ScalarAttributeType.S)
            }, new ProvisionedThroughput()
            {
                ReadCapacityUnits = 1,
                WriteCapacityUnits = 1,
            });
        }
        catch (ResourceInUseException)
        {
            // ignore exception, because there already is a table
        }

        try
        {
            await _client.CreateTableAsync("MatchStat", new List<KeySchemaElement>()
            {
                new("Id", KeyType.HASH)
            }, new List<AttributeDefinition>() {
                new("Id", ScalarAttributeType.S)
            }, new ProvisionedThroughput()
            {
                ReadCapacityUnits = 1,
                WriteCapacityUnits = 1,
            });
        }
        catch (ResourceInUseException)
        {
        }
    }
}
