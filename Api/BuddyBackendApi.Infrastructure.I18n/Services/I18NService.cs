using System.Globalization;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.Infrastructure.I18n.Services;

/// <summary>
/// Translates strings based on the translation files (.resx)
/// </summary>
public class I18NService : II18NService
{
    /// <summary>
    /// Translates a string to the specified language. Fallbacks to English if not available in target language.
    /// </summary>
    /// <param name="stringId">ID of the string (see .resx files)</param>
    /// <param name="language">Language you want to translate to</param>
    /// <returns>Translated string</returns>
    public string Translate(string stringId, Language language)
    {
        var cultureInfo = CultureInfo.GetCultureInfoByIetfLanguageTag(LanguageHelpers.ToCode(language));
        return Translate(stringId, cultureInfo);
    }

    /// <summary>
    /// Translates a string to the specified langauge. Fallbacks to English if not existant
    /// </summary>
    /// <param name="stringId">String id</param>
    /// <param name="cultureInfo">Target culture info</param>
    /// <returns></returns>
    public string Translate(string stringId, CultureInfo cultureInfo)
    {
        var text = i18n.ResourceManager.GetString(stringId, cultureInfo);
        if (!string.IsNullOrEmpty(text))
            return text;

        // Use English as fallback
        var englishCulture = CultureInfo.GetCultureInfoByIetfLanguageTag(LanguageHelpers.ToCode(Language.English));
        return i18n.ResourceManager.GetString(stringId, englishCulture)!;
    }
}
