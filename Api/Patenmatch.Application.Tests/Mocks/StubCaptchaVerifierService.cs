using System.Threading.Tasks;
using Patenmatch.Application.Interfaces;

namespace Patenmatch.Application.Tests.Mocks;

public class StubCaptchaVerifierService : ICaptchaVerifyService
{
    public Task<bool> Verify(string captchaToken)
    {
        return Task.FromResult(true);
    }
}
