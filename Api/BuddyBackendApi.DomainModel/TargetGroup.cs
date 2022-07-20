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
    // TODO: Consider moving the files to an external translation file
    private static readonly Dictionary<Language, Dictionary<TargetGroup, (string, string)>> Translations = new()
    {
        {Language.English, new Dictionary<TargetGroup, (string, string)>() {
            {TargetGroup.Families, ("Family", "You are looking for companionship and support in various matters for your, or a, family. You will then get matched with a family from Germany.")},
            {TargetGroup.Children, ("Child", "You are looking for a mentor for a child, who will assist and support with schoolwork, reading, and social relationships. The child will get matched with an adult that has undergone all relevant security checks.")},
            {TargetGroup.Seniors, ("Senior", "You are looking for a mentor who take care of the arrival process of seniors in Germany. The person will get matched with an adult person who wants to support elderly people.")},
            {TargetGroup.Individual, ("Individual (Adult)", "As an adult, you are looking for a person who can help you with daily challenges within the arrival process in Germany but also to build new social contacts and friendships.")},
        }},
        {Language.German, new Dictionary<TargetGroup, (string, string)>
        {
            {TargetGroup.Families, ("Familie", "Du suchst Begleitung und Unterstützung in verschiedenen Belangen für deine, bzw. eine Familie. Du wirst mit einer deutschen Familie zusammengebracht.")},
            {TargetGroup.Children, ("Kind", "Du suchst nach einer Patenschaft für ein Kind, welche bei Schulaufgaben, Lesen und sozialen Beziehungen unterstützt und zur Seite steht. Das Kind wird mit einem Erwachsenen zusammengebracht, der alle relevanten Sicherheitsüberprüfungen durchlaufen hat.")},
            {TargetGroup.Seniors, ("Senior:in", "Du suchst eine Patenschaft für Senioren, die sich um den Ankunftsprozess in Deutschland kümmert. Die Person wird mit einer erwachsenen Person zusammengebracht, die ältere Menschen unterstützen möchte.")},
            {TargetGroup.Individual, ("Einzelperson (Erwachsener)", "Als Erwachsener suchst du eine Person, die dir bei den täglichen Herausforderungen des Ankommens in Deutschland helfen kann, aber auch um neue soziale Kontakte und Freundschaften aufzubauen.")},
        }},
        {Language.Ukrainian, new Dictionary<TargetGroup, (string, string)>
        {
            {TargetGroup.Families, ("Для родини", "Вам потрібна допомога з різноманітних питань для вашої родини. Ми підберемо для вас родину-наставника з Німеччини.")},
            {TargetGroup.Children, ("Для дитини", "Ви шукаєте наставника для дитини, який допомагатиме та підтримуватиме її у навчанні та соціальній адаптації. Ми підберемо для дитини дорослого наставника, який пройшов усі необхідні перевірки безпеки та компетентності.")},
            {TargetGroup.Seniors, ("Для людей похилого віку", "Ви шукаєте помічника, який би допоміг з прибуттям літніх людей до Німеччини. Ми знайдемо помічника, який опікуватиметься наставника, який  людей похилого віку.")},
            {TargetGroup.Individual, ("Для вас особисто", "Ви шукаєте наставника, який допоможе вам із питаннями, які виникатимуть під час прибуття до Німеччини, а також налагодити нові соціальні контакти та дружбу.")}
        }},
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
