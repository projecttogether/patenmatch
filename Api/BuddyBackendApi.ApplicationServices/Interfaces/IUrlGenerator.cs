namespace BuddyBackendApi.ApplicationServices.Interfaces;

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

    /// <summary>
    /// Generates an URL for storing the QA process result
    /// </summary>
    /// <param name="token">Token that authenticates the user and holds all required information</param>
    /// <param name="contacted">Whether or not the user was contacted by the organization</param>
    /// <returns></returns>
    string GenerateQaResultUrl(string token, bool contacted);
}
