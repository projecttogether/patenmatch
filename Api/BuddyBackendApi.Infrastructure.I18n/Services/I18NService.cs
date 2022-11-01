using System.Reflection;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.DomainModel;
using I18Next.Net;
using I18Next.Net.Backends;
using I18Next.Net.Plugins;

namespace BuddyBackendApi.Infrastructure.I18n.Services;

/// <summary>
/// Translates strings based on i18next translation system
/// </summary>
public class I18NService : II18NService
{
    private readonly I18NextNet _i18Next;

    public I18NService()
    {
        // Initialize i18next translation system based on the language files in the "LanguageFiles" folder.
        // Note that the files in the LanguageFiles directory need to be marked as copied to the output directory
        // via the IDE settings (or by editing the csproj file).
        var backend = new JsonFileBackend(GetI18NRoot());
        var translator = new DefaultTranslator(backend);
        _i18Next = new I18NextNet(backend, translator);

        // Use English as a fallback language if no other languages are available
        _i18Next.SetFallbackLanguages("en");
    }

    private static string GetI18NRoot()
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        return Path.Combine(Path.GetDirectoryName(assemblyPath)!, "LanguageFiles");
    }

    /// <summary>
    /// Translates a string to the specified language. Fallbacks to English if not available in target language.
    /// </summary>
    /// <param name="stringId">ID of the string (see .resx files)</param>
    /// <param name="language">Language you want to translate to</param>
    /// <param name="args">Arguments to insert into the placeholders</param>
    /// <returns>Translated string</returns>
    public string Translate(string stringId, Language language, object? args)
    {
        return Translate(stringId, LanguageHelpers.ToCode(language), args);
    }

    /// <summary>
    /// Translates a string to the specified language. Fallbacks to English if not existing
    /// </summary>
    /// <param name="stringId">String id</param>
    /// <param name="languageCode"></param>
    /// <param name="args">Arguments to insert into the placeholders</param>
    /// <returns></returns>
    public string Translate(string stringId, string languageCode, object? args)
    {
        // The namespace is equivalent to the JSON file name
        return _i18Next.T(languageCode, "backend", stringId, args);
    }
}
