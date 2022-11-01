namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Supported languages
/// </summary>
public enum Language
{
    English,
    German,
    Ukrainian,
    Arabic,
    Persian,
    French,
    Pashto,
    Russian,
    Turkish,
}

public static class LanguageHelpers
{
    /// <summary>
    /// Parses the language from a language code
    /// </summary>
    /// <param name="code">ISO 639-1 language code (e.g. en, de)</param>
    /// <returns>The parsed language. If not parseable, returns english as a fallback</returns>
    public static Language ParseFromCode(string? code)
    {
        return code switch
        {
            "en" => Language.English,
            "de" => Language.German,
            "uk" => Language.Ukrainian,
            "ar" => Language.Arabic,
            "fa" => Language.Persian,
            "fr" => Language.French,
            "ps" => Language.Pashto,
            "ru" => Language.Russian,
            "tr" => Language.Turkish,
            _ => Language.English,
        };
    }

    /// <summary>
    /// Converts a language to a language code
    /// </summary>
    /// <param name="language">Language you want to convert</param>
    /// <returns>The associated ISO 639-1 language code</returns>
    /// <exception cref="ArgumentOutOfRangeException">If an unknown language is passed</exception>
    public static string ToCode(Language language)
    {
        return language switch
        {
            Language.English => "en",
            Language.German => "de",
            Language.Ukrainian => "uk",
            Language.Arabic => "ar",
            Language.Persian => "fa",
            Language.French => "fr",
            Language.Pashto => "ps",
            Language.Russian => "ru",
            Language.Turkish => "tr",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, null)
        };
    }

    /// <summary>
    /// Converts a language to a human-friendly name
    /// </summary>
    /// <param name="language">Language</param>
    /// <returns>Name string</returns>
    /// <exception cref="ArgumentOutOfRangeException">If an unknown language is passed<</exception>
    public static string ToHumanFriendlyGerman(Language language)
    {
        return language switch
        {
            Language.English => "Englisch",
            Language.German => "Deutsch",
            Language.Ukrainian => "Ukrainisch",
            Language.Arabic => "Arabisch",
            Language.Persian => "Persisch",
            Language.French => "Französisch",
            Language.Pashto => "Paschtu",
            Language.Russian => "Russisch",
            Language.Turkish => "Türkisch",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, null)
        };
    }

    /// <summary>
    /// Check if the language is right-to-left (RTL)
    /// </summary>
    /// <param name="language">Language name</param>
    /// <returns></returns>
    public static bool IsRtl(Language language)
    {
        return language switch
        {
            Language.Arabic => true,
            Language.Persian => true,
            Language.Pashto => true,
            _ => false
        };
    }
}
