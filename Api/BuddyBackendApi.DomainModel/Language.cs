namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Support languages
/// </summary>
public enum Language
{
    English,
    German,
}

public static class LanguageHelpers
{
    /// <summary>
    /// Parses the language from a language code
    /// </summary>
    /// <param name="code">Language code (e.g. en, de)</param>
    /// <returns>The parsed language. If not parseable, returns english as a fallback</returns>
    public static Language ParseFromCode(string? code)
    {
        return code switch
        {
            "en" => Language.English,
            "de" => Language.German,
            _ => Language.English,
        };
    }
}
