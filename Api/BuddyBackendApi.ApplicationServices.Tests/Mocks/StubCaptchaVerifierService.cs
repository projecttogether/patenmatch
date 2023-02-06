using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;

namespace BuddyBackendApi.ApplicationServices.Tests.Mocks;

public class StubCaptchaVerifierService : ICaptchaVerifyService
{
    public Task<bool> Verify(string captchaToken)
    {
        return Task.FromResult(true);
    }
}
