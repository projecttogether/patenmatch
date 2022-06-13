namespace BuddyBackendApi.DomainServices.ApplicationServices;

/// <summary>
/// Generates URLs based on information known by the infrastructure
/// </summary>
public interface IUrlGenerator
{
    /// <summary>
    /// Generates a match confirm url
    /// </summary>
    /// <param name="token"></param>
    /// <param name="redirectUrl"></param>
    /// <returns></returns>
    string GenerateMatchConfirmUrl(string token, string redirectUrl);
}
