using System.Collections.Generic;
using System.Threading.Tasks;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Tests.Mocks;

namespace BuddyBackendApi.DomainServices.Tests.Fixtures;

public static class OrganizationTestDataBuilder
{
    public static async Task<FakeOrganizationRepository> TwoWithDifferentLocationAndCapacity(bool orgsEnabled = true)
    {
        var fakeOrganizationRepository = new FakeOrganizationRepository();
        var targetGroups = new List<TargetGroup>() { TargetGroup.Families };

        await fakeOrganizationRepository.CreateOrganization(orgsEnabled, orgsEnabled, "TestOrg1", "t@e.com",
            "http://testorg1.com", targetGroups, new GeoPosition(0, 0), "00000",
            200, 3, "Info Text Org 1");

        await fakeOrganizationRepository.CreateOrganization(orgsEnabled, orgsEnabled, "TestOrg2", "t@e.com",
            "http://testorg2.com", targetGroups, new GeoPosition(1, 0), "00000",
            200, 1, "Info Text Org 2");

        return fakeOrganizationRepository;
    }

    public static Organization Any()
    {
        return new Organization(true, true, "Test", "test@example.com",
            "http://example.com", new List<TargetGroup>(), 1, "Info text");
    }

    public static Organization WithCapacity(int capacity)
    {
        var organization = Any();
        organization.Capacity = capacity;
        return organization;
    }

    public static Organization WithTargetGroups(params TargetGroup[] targetGroups)
    {
        var organization = Any();
        organization.TargetGroups = targetGroups;
        return organization;
    }

    /// <summary>
    /// Constructs a match query that leads to a successful match with the organization created here,
    /// but better matches "TestOrg1"
    /// </summary>
    /// <returns></returns>
    public static MatchQuery NewMatchQuerySuccessfulMatchWithTestOrg1()
    {
        return new MatchQuery("Max", "Mustermann",
            "test@example.com", new GeoPosition(0, 0), "23564",
            TargetGroup.Families, Language.English, "tests", "http://test.tld");
    }

    /// <summary>
    /// Constructs a match query that leads to no match with the organization created here
    /// </summary>
    /// <returns></returns>
    public static MatchQuery NewMatchQueryNoMatch()
    {
        return new MatchQuery("Max", "Mustermann",
            "test@example.com", new GeoPosition(90, 100), "23564",
            TargetGroup.Children, Language.English, "tests", "http://test.tld");
    }

}
