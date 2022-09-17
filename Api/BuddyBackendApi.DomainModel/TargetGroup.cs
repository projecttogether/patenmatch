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
        {TargetGroup.Families, ("backend.target_group.family.name", "backend.target_group.family.desc")},
        {TargetGroup.Children, ("backend.target_group.child.name", "backend.target_group.child.desc")},
        {TargetGroup.Seniors, ("backend.target_group.seniors.name", "backend.target_group.seniors.desc")},
        {TargetGroup.Individual, ("backend.target_group.individual.name", "backend.target_group.individual.desc")},
        {TargetGroup.Adolescent, ("backend.target_group.adolescent.name", "backend.target_group.adolescent.desc")},
        {TargetGroup.Student, ("backend.target_group.student.name", "backend.target_group.student.desc")},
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
