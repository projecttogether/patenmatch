namespace BuddyBackendApi.DomainModel;

public enum Purpose
{
    Families,
    Children,
    Seniors,
    Individual,
}

/// <summary>
/// Helper class for getting textual names for each purpose
/// </summary>
public static class PurposeNames
{
    private static readonly Dictionary<Language, Dictionary<Purpose, string>> Translations = new()
    {
        {Language.English, new Dictionary<Purpose, string>() {
            { Purpose.Families, "Families" },
            { Purpose.Children, "Children" },
            { Purpose.Seniors, "Seniors" },
            { Purpose.Individual, "Individual" },
        }},
        { Language.German, new Dictionary<Purpose, string>()
        {
            { Purpose.Families, "Familien" },
            { Purpose.Children, "Kinder" },
            { Purpose.Seniors, "Senioren" },
            { Purpose.Individual, "Einzelperson" },
        }}
    };

    /// <summary>
    /// Returns a textual name for a single purpose
    /// </summary>
    /// <param name="purpose"></param>
    /// <param name="language">Language the output should be translated to</param>
    /// <returns></returns>
    public static string Get(Purpose purpose, Language language)
    {
        return Translations[language][purpose];
    }

    /// <summary>
    /// Returns all purposes and their textual name
    /// </summary>
    /// <param name="language">Language the output should be translated to</param>
    /// <returns></returns>
    public static IEnumerable<(Purpose, string)> GetAll(Language language)
    {
        return Enum.GetValues<Purpose>().Select(purpose => (purpose, Get(purpose, language)));
    }
}
