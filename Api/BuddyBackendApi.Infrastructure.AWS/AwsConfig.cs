namespace BuddyBackendApi.Infrastructure.AWS;

/// <summary>
/// AWS configuration
/// </summary>
public class AwsConfig
{
    /// <summary>
    /// AWS region (e.g. eu-central-1)
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    /// Prefix name for the project (as used for email templates)
    /// </summary>
    public string ProjectPrefix { get; set; } = null!;

    public string LogoUploadBucketName { get; set; } = null!;

    public string LogoUploadBucketUrl { get; set; } = null!;
}
