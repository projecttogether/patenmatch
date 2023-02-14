namespace BuddyBackendApi.ApplicationServices.Interfaces;

/// <summary>
/// Verifies a token received from a captcha service
/// </summary>
public interface ICaptchaVerifyService
{
    /// <summary>
    /// Verifies a token received from a captcha service
    /// </summary>
    /// <param name="captchaToken">Captcha response token</param>
    /// <returns>true if successful, false otherwise (e.g. incorrect)</returns>
    Task<bool> Verify(string captchaToken);
}
