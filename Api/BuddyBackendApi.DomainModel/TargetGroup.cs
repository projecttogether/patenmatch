namespace BuddyBackendApi.DomainModel;

public enum TargetGroup
{
    Families,
    Children,
    Seniors,
    Individual,
}

/// <summary>
/// Small wrapper around name and description
/// </summary>
/// <param name="Name"></param>
/// <param name="Description"></param>
public record TargetGroupInfo(string Name, string Description);

/// <summary>
/// Helper class for getting textual names for each purpose
/// </summary>
public static class TargetGroupNames
{
    private static readonly Dictionary<Language, Dictionary<TargetGroup, (string, string)>> Translations = new()
    {
        {Language.English, new Dictionary<TargetGroup, (string, string)>() {
            { TargetGroup.Families, ("Families", "TODO") },
            { TargetGroup.Children, ("Children", "TODO") },
            { TargetGroup.Seniors, ("Seniors", "TODO") },
            { TargetGroup.Individual, ("Individual", "TODO") },
        }},
        {Language.German, new Dictionary<TargetGroup, (string, string)>()
        {
            { TargetGroup.Families, ("Familien", "TODO") },
            { TargetGroup.Children, ("Kinder", "TODO") },
            { TargetGroup.Seniors, ("Senioren", "TODO") },
            { TargetGroup.Individual, ("Einzelperson", "TODO") },
        }}
    };

    /// <summary>
    /// Returns a textual name for a single purpose
    /// </summary>
    /// <param name="targetGroup"></param>
    /// <param name="language">Language the output should be translated to</param>
    /// <returns></returns>
    public static TargetGroupInfo Get(TargetGroup targetGroup, Language language)
    {
        var (name, description) = Translations[language][targetGroup];
        return new TargetGroupInfo(name, description);
    }

    /// <summary>
    /// Returns all purposes and their textual name
    /// </summary>
    /// <param name="language">Language the output should be translated to</param>
    /// <returns></returns>
    public static IEnumerable<(TargetGroup, TargetGroupInfo)> GetAll(Language language)
    {
        return Enum.GetValues<TargetGroup>().Select(targetGroup => (targetGroup, Get(targetGroup, language)));
    }
}
