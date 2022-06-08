using System.Collections.Generic;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Tests.Mocks;

namespace BuddyBackendApi.DomainServices.Tests.Fixtures;

public static class OrganizationTestDataBuilder
{
    public static async Task<IOrganizationRepository> TwoWithDifferentLocationAndCapacity()
    {
        var fakeOrganizationRepository = new FakeOrganizationRepository();
        var purposes = new List<Purpose>() { Purpose.Families };

        await fakeOrganizationRepository.CreateOrganization("TestOrg1", "t@e.com",
            purposes, new GeoPosition(0, 0), "00000",
            200, 3);

        await fakeOrganizationRepository.CreateOrganization("TestOrg2", "t@e.com",
            purposes, new GeoPosition(1, 0), "00000",
            200, 1);

        return fakeOrganizationRepository;
    }

    /// <summary>
    /// Constructs a match query that leads to a successful match with the organization created here
    /// </summary>
    /// <returns></returns>
    public static MatchQuery NewMatchQuerySuccessfulMatch()
    {
        return new MatchQuery("Max", "Mustermann",
            "test@example.com", new GeoPosition(0, 0), Purpose.Families, Language.English);
    }

    /// <summary>
    /// Constructs a match query that leads to no match with the organization created here
    /// </summary>
    /// <returns></returns>
    public static MatchQuery NewMatchQueryNoMatch()
    {
        return new MatchQuery("Max", "Mustermann",
            "test@example.com", new GeoPosition(90, 100), Purpose.Children,
            Language.English);
    }

}
