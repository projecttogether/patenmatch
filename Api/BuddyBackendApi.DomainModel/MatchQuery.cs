namespace BuddyBackendApi.DomainModel;

public class MatchQuery
{
    public GeoPosition Location { get; init; }

    public Purpose Purpose { get; init; }

    public MatchQuery(GeoPosition location, Purpose purpose)
    {
        Location = location;
        Purpose = purpose;
    }
}
