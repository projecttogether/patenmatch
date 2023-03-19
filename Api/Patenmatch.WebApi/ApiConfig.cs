namespace Patenmatch.WebApi;

/// <summary>
/// Web API configuration
/// </summary>
public class ApiConfig
{
    /// <summary>
    /// API key for internal API
    /// </summary>
    public string ApiKey { get; set; } = null!;

    /// <summary>
    /// Base url the app is listening to
    /// </summary>
    public string BaseUrl { get; set; } = null!;

    /// <summary>
    /// App version (Git tag) set by the Docker container
    /// </summary>
    public string AppVersion { get; set; } = null!;
}
