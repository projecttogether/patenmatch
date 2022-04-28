namespace BuddyBackendApi.DomainModel;

public class MatchQuery
{
    public GeoPosition Location { get; init; }

    public MatchQuery(GeoPosition location)
    {
        Location = location;
    }
}
