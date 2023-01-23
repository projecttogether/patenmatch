using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.Infrastructure.AWSStubs.Services;

public class FakeOrganizationLogoUploadService : IOrganizationLogoUploadService
{
    private readonly Dictionary<Guid, MemoryStream> _logos = new();

    public Task UploadLogo(Guid organizationId, Stream data, string contentType)
    {
        var memoryStream = new MemoryStream();
        data.CopyTo(memoryStream);

        _logos.Add(organizationId, memoryStream);

        return Task.CompletedTask;
    }

    public string? GetLogoUrl(Guid organizationId)
    {
        if (_logos.TryGetValue(organizationId, out var logoStream))
        {
            var logoBase64 = Convert.ToBase64String(logoStream.GetBuffer());
            return "data:image/png;base64," + logoBase64;
        }

        return null;
    }
}
