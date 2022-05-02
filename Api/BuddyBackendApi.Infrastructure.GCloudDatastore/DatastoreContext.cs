

using Google.Cloud.Firestore;

namespace BuddyBackendApi.Infrastructure.GCloudDatastore;

public class DatastoreConfig
{
    public string? ProjectId { get; set; }
    public string? CredentialsPath { get; set; }
}

public class DatastoreContext
{
    public FirestoreDb Database { get; }

    public DatastoreContext(DatastoreConfig config)
    {
        var credentials = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
        if (string.IsNullOrEmpty(credentials))
        {
            if (!string.IsNullOrEmpty(config.CredentialsPath))
                Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", config.CredentialsPath);
            else
                throw new InvalidOperationException("Missing GOOGLE_APPLICATION_CREDENTIALS");
        }

        Database = FirestoreDb.Create(config.ProjectId);
    }

    public CollectionReference OrganizationCollection => Database.Collection("Organization");
}
