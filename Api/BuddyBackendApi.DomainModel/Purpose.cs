namespace BuddyBackendApi.DomainModel;

public enum Purpose
{
    Families,
    TestPurpose1,
    TestPurpose2,
}

/// <summary>
/// Helper class for getting textual names for each purpose
/// </summary>
public static class PurposeNames
{
    /// <summary>
    /// Returns a textual name for a single purpose
    /// </summary>
    /// <param name="purpose"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static string Get(Purpose purpose)
    {
        return purpose switch
        {
            Purpose.Families => "Familien",
            Purpose.TestPurpose1 => "TestPurpose1",
            Purpose.TestPurpose2 => "TestPurpose2",
            _ => throw new ArgumentOutOfRangeException(nameof(purpose), purpose, null)
        };
    }

    /// <summary>
    /// Returns all purposes and their textual name
    /// </summary>
    /// <returns></returns>
    public static IEnumerable<(Purpose, string)> GetAll()
    {
        return Enum.GetValues<Purpose>().Select(purpose => (purpose, Get(purpose)));
    }
}
