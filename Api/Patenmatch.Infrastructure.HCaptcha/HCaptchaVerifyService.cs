using System.Net.Http.Json;
using System.Text.Json.Serialization;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace Patenmatch.Infrastructure.HCaptcha;

internal class HCaptchaResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }
}

public class HCaptchaVerifyService : ICaptchaVerifyService
{
    private HttpClient _http = new();

    private HCaptchaOptions _options;

    public HCaptchaVerifyService(HCaptchaOptions options)
    {
        _options = options;
    }

    public async Task<bool> Verify(string captchaToken)
    {
        var requestParams = new Dictionary<string, string>()
        {
            { "secret", _options.Secret },
            { "response", captchaToken }
        };

        var responseBody = await _http.PostAsync("https://hcaptcha.com/siteverify", new FormUrlEncodedContent(requestParams));
        var response = await responseBody.Content.ReadFromJsonAsync<HCaptchaResponse>();
        return response.Success;
    }
}
