using BuddyBackendApi.DomainModel;

namespace BuddyBackendApi.ApplicationServices.Interfaces;

/// <summary>
/// Handles translations based on string IDs
/// </summary>
public interface II18NService
{
    /// <summary>
    /// Translates a string to the specified language
    /// </summary>
    /// <param name="stringId">ID of the string (see .resx files)</param>
    /// <param name="language">Language you want to translate to</param>
    /// <param name="args">Arguments to insert into the placeholders</param>
    /// <returns>Translated string</returns>
    string Translate(string stringId, Language language, object? args = null);
}
