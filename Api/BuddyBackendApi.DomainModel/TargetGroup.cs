namespace BuddyBackendApi.DomainModel;

/// <summary>
/// Target groups
/// ONLY APPEND VALUES TO THIS ENUM
/// (the underlying integer values are used in the database)
/// </summary>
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
/// <param name="Name">Name string id</param>
/// <param name="Description">Description string id</param>
public record TargetGroupInfo(string Name, string Description);

/// <summary>
/// Helper class for getting textual names for each purpose
/// </summary>
public static class TargetGroupNames
{
    private static readonly Dictionary<TargetGroup, (string, string)> StringIds = new()
    {
        {TargetGroup.Families, ("target_group.family.name", "target_group.family.desc")},
        {TargetGroup.Children, ("target_group.child.name", "target_group.child.desc")},
        {TargetGroup.Seniors, ("target_group.seniors.name", "target_group.seniors.desc")},
        {TargetGroup.Individual, ("target_group.individual.name", "target_group.individual.desc")},
        {TargetGroup.Adolescent, ("target_group.adolescent.name", "target_group.adolescent.desc")},
        {TargetGroup.Student, ("target_group.student.name", "target_group.student.desc")},
    };

    /// <summary>
    /// Returns a textual name for a single purpose
    /// </summary>
    /// <param name="targetGroup"></param>
    /// <returns></returns>
    public static TargetGroupInfo Get(TargetGroup targetGroup)
    {
        var (name, description) = StringIds[targetGroup];
        return new TargetGroupInfo(name, description);
    }

    /// <summary>
    /// Returns all purposes and their textual name
    /// </summary>
    /// <returns></returns>
    public static IEnumerable<(TargetGroup, TargetGroupInfo)> GetAll()
    {
        return Enum.GetValues<TargetGroup>().Select(targetGroup => (targetGroup, Get(targetGroup)));
    }
}
