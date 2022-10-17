using System.Security.Cryptography.X509Certificates;

namespace BuddyBackendApi.Infrastructure.AWS;

public static class AwsCerts
{
    /// <summary>
    /// Loads the AWS certs (required for accessing the AWS database service) into the cert store
    /// </summary>
    public static void LoadCerts()
    {
        var localTrustStore = new X509Store(StoreName.Root);
        var certCollection = new X509Certificate2Collection();
        certCollection.Import("global-bundle.p7b");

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
}
