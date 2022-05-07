using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using Google.Cloud.Firestore;
using Google.Type;

namespace BuddyBackendApi.Infrastructure.GCloudDatastore.Repositories;

[FirestoreData]
public class FsOrganization
{
    [FirestoreDocumentId]
    public string? Id { get; set; }

    [FirestoreProperty]
    public string Name { get; set; } = "";

    [FirestoreProperty]
    public string EMail { get; set; } = "";

    [FirestoreProperty]
    public ICollection<Purpose> Purposes { get; set; } = new List<Purpose>();

    [FirestoreProperty]
    public LatLng Location { get; set; } = new LatLng() { Latitude = 0, Longitude = 0 };

    [FirestoreProperty]
    public double MaxDistanceKm { get; set; }

    [FirestoreProperty]
    public int Capacity { get; set; }
}

public class OrganizationRepositoryGCloudDatastore : IOrganizationRepository
{
    private readonly DatastoreContext _context;

    public OrganizationRepositoryGCloudDatastore(DatastoreContext context)
    {
        _context = context;
    }

    public async Task<Organization> CreateOrganization(string name, string email, ICollection<Purpose> purposes,
        GeoPosition location, double maxDistanceKm, int capacity)
    {
        var organization = new FsOrganization()
        {
            Name = name,
            EMail = email,
            Purposes = purposes,
            Location = new LatLng() { Latitude = location.Latitude, Longitude = location.Longitude },
            MaxDistanceKm = maxDistanceKm,
            Capacity = capacity,
        };

        var document = await _context.OrganizationCollection.AddAsync(organization);

        return MapToOrganization(organization);
    }

    public async Task<IEnumerable<Organization>> FindAll()
    {
        var snapshot = await _context.OrganizationCollection.GetSnapshotAsync();
        return snapshot.Documents
            .Select(document => MapToOrganization(document.ConvertTo<FsOrganization>()));
    }

    public async Task<IEnumerable<Organization>> FindByMandatoryCriteria(GeoPosition userLocation, Purpose purpose)
    {
        var query = _context.OrganizationCollection.WhereArrayContains("Purposes", purpose);
        var snapshot = await query.GetSnapshotAsync();

        return snapshot.Documents.Select(document => MapToOrganization(document.ConvertTo<FsOrganization>()))
            .Where(org => org.Location.DistanceTo(userLocation) <= org.MaxDistanceKm);
    }

    public async Task<Organization?> FindById(string id)
    {
        var snapshot = await _context.OrganizationCollection.Document(id).GetSnapshotAsync();
        return MapToOrganization(snapshot.ConvertTo<FsOrganization>());
    }

    public async Task<Organization> UpdateOrganization(string id, string name, string email, ICollection<Purpose> purposes,
        GeoPosition location, double maxDistanceKm, int capacity)
    {
        var organization = new FsOrganization()
        {
            Name = name,
            EMail = email,
            Purposes = purposes,
            Location = new LatLng() { Latitude = location.Latitude, Longitude = location.Longitude },
            MaxDistanceKm = maxDistanceKm,
            Capacity = capacity,
        };
        await _context.OrganizationCollection.Document(id).SetAsync(organization);

        return await FindById(id) ?? throw new InvalidOperationException();
    }

    public async Task DeleteOrganization(string id)
    {
        await _context.OrganizationCollection.Document(id).DeleteAsync();
    }

    private static Organization MapToOrganization(FsOrganization org)
    {
        return new Organization(org.Name, org.EMail, org.Purposes,
            new GeoPosition(org.Location.Latitude, org.Location.Longitude), org.MaxDistanceKm, org.Capacity)
        {
            Id = org.Id
        };
    }
}
