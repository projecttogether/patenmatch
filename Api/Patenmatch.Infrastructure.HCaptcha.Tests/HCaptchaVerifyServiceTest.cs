using System.Threading.Tasks;
using Xunit;

namespace Patenmatch.Infrastructure.HCaptcha.Tests;

public class HCaptchaVerifyServiceTest
{
    private readonly HCaptchaOptions _options = new()
    {
        // Test account, see https://docs.hcaptcha.com/
        Secret = "0x0000000000000000000000000000000000000000"
    };

    [Fact]
    public async Task ShouldVerifySuccessWithTestCredentials()
    {
        var verifyService = new HCaptchaVerifyService(_options);
        Assert.True(await verifyService.Verify("10000000-aaaa-bbbb-cccc-000000000001"));
    }

    [Fact]
    public async Task ShouldVerifyFailureWithTestCredentials()
    {
        var verifyService = new HCaptchaVerifyService(_options);
        Assert.False(await verifyService.Verify("wrong_response_token"));
    }
}
