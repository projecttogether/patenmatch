using System.Security.Cryptography.X509Certificates;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Infrastructure.MongoDB.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace BuddyBackendApi.Infrastructure.MongoDB;

/// <summary>
/// MongoDB database configuration
/// </summary>
public class MongoConfig
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Host { get; set; } = null!;

    public string Database { get; set; } = null!;

    public string Args { get; set; } = null!;

    public string CACert { get; set; } = null!;
}

/// <summary>
/// MongoDB context that holds access to the collections
/// and configures the tyope mappings
/// </summary>
public class MongoContext
{
    private readonly MongoClient _client;
    private readonly IMongoDatabase _database;

    public MongoContext(MongoConfig config)
    {
        BsonDefaults.GuidRepresentation = GuidRepresentation.Standard;

        if (!string.IsNullOrEmpty(config.CACert))
        {
            var localTrustStore = new X509Store(StoreName.Root);
            var certCollection = new X509Certificate2Collection();
            certCollection.Import(config.CACert);

            try
            {
                localTrustStore.Open(OpenFlags.ReadWrite);
                localTrustStore.AddRange(certCollection);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Root certificate import failed: " + ex.Message);
                throw;
            }
            finally
            {
                localTrustStore.Close();
            }
        }

        var settings = MongoClientSettings.FromUrl(
                new MongoUrl($"mongodb://{config.Username}:{config.Password}@{config.Host}{config.Args}"));

        _client = new MongoClient(settings);

        _database = _client.GetDatabase(config.Database);

        SetupMappings();
    }

    private void SetupMappings()
    {
        RegisterMapping<Organization>(cm =>
        {
            cm.AutoMap();
            cm.MapIdProperty(c => c.Id);
            cm.MapProperty(c => c.Location).SetSerializer(new GeoPositionSerializer());
        });

        RegisterMapping<MatchStat>(cm =>
        {
            cm.AutoMap();
            cm.MapIdProperty(c => c.Id);
            cm.MapProperty(c => c.Location).SetSerializer(new GeoPositionSerializer());
        });
    }

    private void RegisterMapping<T>(Action<BsonClassMap<T>> classMapInitializer)
    {
        if (!BsonClassMap.IsClassMapRegistered(typeof(T)))
        {
            BsonClassMap.RegisterClassMap<T>(classMapInitializer);
        }
    }

    public IMongoCollection<Organization> OrganizationCollection => _database.GetCollection<Organization>("organizations");

    public IMongoCollection<MatchStat> MatchStatCollection => _database.GetCollection<MatchStat>("match_stats");
}
