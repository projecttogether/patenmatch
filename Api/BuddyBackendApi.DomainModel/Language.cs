namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Support languages
/// </summary>
public enum Language
{
    English,
    German,
    Ukrainian,
    Arabic,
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
            "ua" => Language.Ukrainian,
            "ar" => Language.Arabic,
            _ => Language.English,
        };
    }

    /// <summary>
    /// Converts a language to a language code
    /// </summary>
    /// <param name="language">Language you want to convert</param>
    /// <returns>The associated language code</returns>
    /// <exception cref="ArgumentOutOfRangeException">If an unknown language is passed</exception>
    public static string ToCode(Language language)
    {
        return language switch
        {
            Language.English => "en",
            Language.German => "de",
            Language.Ukrainian => "ua",
            Language.Arabic => "ar",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, null)
        };
    }
}
