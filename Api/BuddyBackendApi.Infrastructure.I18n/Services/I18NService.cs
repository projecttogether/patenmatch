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
    /// Translates a string to the specified language
    /// </summary>
    /// <param name="stringId">ID of the string (see .resx files)</param>
    /// <param name="language">Language you want to translate to</param>
    /// <returns>Translated string</returns>
    public string Translate(string stringId, Language language)
    {
        var cultureInfo = CultureInfo.GetCultureInfoByIetfLanguageTag(LanguageHelpers.ToCode(language));

        return i18n.ResourceManager.GetString(stringId, cultureInfo)!;
    }
}
