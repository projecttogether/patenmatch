using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.Infrastructure.AWS.Services;

public sealed class S3OrganizationLogoUploadService : IOrganizationLogoUploadService, IDisposable
{
    private readonly AmazonS3Client _client;
    private readonly AwsConfig _awsConfig;

    public S3OrganizationLogoUploadService(AwsConfig awsConfig)
    {
        _awsConfig = awsConfig;
        _client = new AmazonS3Client(RegionEndpoint.GetBySystemName(awsConfig.Region));
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public async Task UploadLogo(Guid organizationId, Stream data, string contentType)
    {
        await _client.PutObjectAsync(new PutObjectRequest()
        {
            BucketName = _awsConfig.LogoUploadBucketName,
            Key = organizationId.ToString(),
            InputStream = data,
            ContentType = contentType,
        });
    }

    public string GetLogoUrl(Guid organizationId)
    {
        return $"{_awsConfig.LogoUploadBucketUrl}/{organizationId.ToString()}";
    }
}
