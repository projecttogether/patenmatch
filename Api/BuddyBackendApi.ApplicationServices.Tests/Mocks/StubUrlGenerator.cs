using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.ApplicationServices.Tests.Mocks;

public class StubUrlGenerator : IUrlGenerator
{
    public string GenerateMatchConfirmUrl(string token, string redirectUrl)
    {
        return $"{token}__{redirectUrl}";
    }
}
