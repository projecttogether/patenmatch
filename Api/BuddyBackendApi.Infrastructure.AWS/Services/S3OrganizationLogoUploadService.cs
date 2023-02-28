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

    public async Task<Guid> UploadLogo(Stream data, string contentType)
    {
        var logoId = Guid.NewGuid();

        await _client.PutObjectAsync(new PutObjectRequest()
        {
            BucketName = _awsConfig.LogoUploadBucketName,
            Key = logoId.ToString(),
            InputStream = data,
            ContentType = contentType,
        });

        return logoId;
    }

    public async Task DeleteLogo(Guid logoId)
    {
        await _client.DeleteObjectAsync(_awsConfig.LogoUploadBucketName, logoId.ToString());
    }

    public string GetLogoUrl(Guid logoId)
    {
        return $"{_awsConfig.LogoUploadBucketUrl}/{logoId.ToString()}";
    }
}
