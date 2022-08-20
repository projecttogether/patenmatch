namespace BuddyBackendApi.DomainModel;

public enum TargetGroup
{
    Families,
    Children,
    Seniors,
    Individual,
    Adolescent,
    Student,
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
            {TargetGroup.Families, ("Family", "You are looking for companionship and support in various matters for your, or a, family.")},
            {TargetGroup.Children, ("Child", "You are looking for a peer for a child, who will assist and support with schoolwork, reading, and social relationships.")},
            {TargetGroup.Seniors, ("Senior", "You are looking for a peer who take care of the arrival process of seniors in Germany.")},
            {TargetGroup.Individual, ("Individual (Adult)", "As an adult, you are looking for a person who can help you with daily challenges within the arrival process in Germany but also to build new social contacts and friendships.")},
            {TargetGroup.Adolescent, ("Adolescent", "As an adolescent, your peer will help you arrive and make friends in the best way possible.")},
            {TargetGroup.Student, ("Student", "As a student, you will be supported in your daily studies and in making friends, so that your time at the university will be more fun.")},
        }},
        {Language.German, new Dictionary<TargetGroup, (string, string)>
        {
            {TargetGroup.Families, ("Familie", "Du suchst Begleitung und Unterstützung in verschiedenen Belangen für deine, bzw. eine Familie.")},
            {TargetGroup.Children, ("Kind", "Du suchst nach einer Patenschaft für ein Kind, welche bei Schulaufgaben, Lesen und sozialen Beziehungen unterstützt und zur Seite steht.")},
            {TargetGroup.Seniors, ("Senior:in", "Du suchst eine Patenschaft für Senior:innen, die sich um den Ankunftsprozess in Deutschland kümmert.")},
            {TargetGroup.Individual, ("Einzelperson (Erwachsener)", "Als Erwachsener suchst du eine Person, die dir bei den täglichen Herausforderungen des Ankommens in Deutschland helfen kann, aber auch um neue soziale Kontakte und Freundschaften aufzubauen.")},
            {TargetGroup.Adolescent, ("Jugendliche:r", "Als jugendliche Person unterstützt dich dein Pate bzw. deine Patin dabei bestmöglich anzukommen und Freundschaften zu knüpfen.")},
            {TargetGroup.Student , ("Student:in", "Als Student:in wirst du im Studienalltag und dem Finden von Bekanntschaften und Freundschaft unterstützt, sodass die Zeit an der Uni mehr Spaß macht.")},
        }},
        {Language.Ukrainian, new Dictionary<TargetGroup, (string, string)>
        {
            {TargetGroup.Families, ("Родина", "Вам потрібна допомога з різноманітних питань для вашої родини.")},
            {TargetGroup.Children, ("Дитина", "Ви шукаєте наставницю/ка для дитини, яка допомагатиме та підтримуватиме її у навчанні та соціальній адаптації.")},
            {TargetGroup.Seniors, ("Літні люди", "Ви шукаєте помічника/цю, який допоможе з приїздом літніх людей до Німеччини та їх інтеграцією в місцеву спільноту.")},
            {TargetGroup.Individual, ("Для себе (Дорослий)", "Ви шукаєте для себе наставникацю,/ який допоможе вам із питаннями, які виникають під час прибуття до Німеччини, а також підтримає у пошуку нових соціальні контактів та друзів.")},
            {TargetGroup.Adolescent, ("Підліток (12-18 років)", "Ми познайомимо тебе (вашу дитину) з однолітком, який допоможе адаптуватись до нового оточення та знайти друзів.")},
            {TargetGroup.Student, ("Студент/ка", "Будучи студентом/кою, ти отримаєш підтримку у навчанні та пошуку друзів, аби твій початок в університеті був легшим.")},
        }},
        {Language.Arabic, new Dictionary<TargetGroup, (string, string)>()
        {
            {TargetGroup.Families, ("أسرة", "أنت تبحث عن الرفقة والدعم في مختلف االمجالات  لعائلتك.")},
            {TargetGroup.Children, ("طفل", "أنت تبحث عن مرافق لطفل ، للدعم في اتمام  العمل المدرسي وتشجيع القراءة و بناء العلاقات الاجتماعية.")},
            {TargetGroup.Seniors, ("كبير السن", "أنت تبحث عن مرافق يعتني بعملية دمج  كبار السن في  ألمانيا.")},
            {TargetGroup.Individual, ("بالغ", "بصفتك شخصا بالغا ، فأنت تبحث عن شخص يمكنه مساعدتك في التحديات اليومية في عملية الدمج في  ألمانيا و لبناء علاقات  اجتماعية و بناء صداقات جديدة.")},
            {TargetGroup.Adolescent, ("مراهق", "كمراهق ، سيساعدك نظيرك على عملية الدمج  وتكوين صداقات بأفضل طريقة ممكنة.")},
            {TargetGroup.Student, ("طالب", "كطالب ، سيتم دعمك في دراستك اليومية وفي تكوين صداقات ، بحيث يكون وقتك في الجامعة أكثر متعة.")},
        }},
        {Language.Persian, new Dictionary<TargetGroup, (string, string)>
        {
            {TargetGroup.Families, ("خانواده", "شما برای خود یا خانواده تان در زمینه های مختلف  نیاز به پشتیبانی و همیاری  دارید.")},
            {TargetGroup.Children, ("کودک", "شما برای یک کودک در زمینه ی کارهای آموزشی/ مدرسه، خواندن و نوشتن و  ایجاد رابطه ی اجتماعی نیاز به پشتیبانی و همیار دارید.")},
            {TargetGroup.Seniors, ("سالمند", "شما برای یک فرد سالمند جهت همیاری و پشتیبانی جهت پیش بردن جریان کارهای اقامت و غیره نیاز دارید.")},
            {TargetGroup.Individual, ("فردی", "شما بعنوان یک فرد عادی برای مشکلات روزمره ی خود در زمینه ی شروع زندگی در آلمان و ارتباط اجتماعی نیاز به همیاری و پشتیبانی دارید.")},
            {TargetGroup.Adolescent, ("جوانان", "شما به عنوان یک فرد جوان  برای یافتن بهترین راه ها جهت ساختن آینده تان نیاز به پشتینی و همیاری دارید.")},
            {TargetGroup.Student, ("دانشجویان", "بعنوان یک دانشجو شما جهت شناخت محیط دانشجوئی و یافتن دوستان مناسب به پشتیانی و همیاری احتیاج دارید.")},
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
