using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.Infrastructure.AWSStubs.Services;

public class FakeOrganizationLogoUploadService : IOrganizationLogoUploadService
{
    private readonly Dictionary<Guid, MemoryStream> _logos = new();

    public Task<Guid> UploadLogo(Stream data, string contentType)
    {
        var logoId = Guid.NewGuid();

        var memoryStream = new MemoryStream();
        data.CopyTo(memoryStream);

        _logos[logoId] = memoryStream;

        return Task.FromResult(logoId);
    }

    public Task DeleteLogo(Guid logoId)
    {
        _logos.Remove(logoId);
        return Task.CompletedTask;
    }

    public string? GetLogoUrl(Guid logoId)
    {
        if (_logos.TryGetValue(logoId, out var logoStream))
        {
            var logoBase64 = Convert.ToBase64String(logoStream.GetBuffer());
            return "data:image/webp;base64," + logoBase64;
        }

        return null;
    }
}
