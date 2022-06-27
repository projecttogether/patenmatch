namespace BuddyBackendApi.DomainModel;

public enum TargetGroup
{
    Families,
    Children,
    Seniors,
    Individual,
}

/// <summary>
/// Helper class for getting textual names for each purpose
/// </summary>
public static class TargetGroupNames
{
    private static readonly Dictionary<Language, Dictionary<TargetGroup, string>> Translations = new()
    {
        {Language.English, new Dictionary<TargetGroup, string>() {
            { TargetGroup.Families, "Families" },
            { TargetGroup.Children, "Children" },
            { TargetGroup.Seniors, "Seniors" },
            { TargetGroup.Individual, "Individual" },
        }},
        { Language.German, new Dictionary<TargetGroup, string>()
        {
            { TargetGroup.Families, "Familien" },
            { TargetGroup.Children, "Kinder" },
            { TargetGroup.Seniors, "Senioren" },
            { TargetGroup.Individual, "Einzelperson" },
        }}
    };

    /// <summary>
    /// Returns a textual name for a single purpose
    /// </summary>
    /// <param name="targetGroup"></param>
    /// <param name="language">Language the output should be translated to</param>
    /// <returns></returns>
    public static string Get(TargetGroup targetGroup, Language language)
    {
        return Translations[language][targetGroup];
    }

    /// <summary>
    /// Returns all purposes and their textual name
    /// </summary>
    /// <param name="language">Language the output should be translated to</param>
    /// <returns></returns>
    public static IEnumerable<(TargetGroup, string)> GetAll(Language language)
    {
        return Enum.GetValues<TargetGroup>().Select(targetGroup => (targetGroup, Get(targetGroup, language)));
    }
}
