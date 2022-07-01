using BuddyBackendApi.DomainServices.ApplicationServices;

namespace BuddyBackendApi.Services;

public class UrlGenerator : IUrlGenerator
{
    private readonly ApiConfig _apiConfig;

    public UrlGenerator(ApiConfig apiConfig)
    {
        _apiConfig = apiConfig;
    }

    public string GenerateMatchConfirmUrl(string token, string redirectUrl)
    {
        return $"{_apiConfig.BaseUrl}/v1/match_query/by_token?token={token}&redirect_url={redirectUrl}";
    }
}
