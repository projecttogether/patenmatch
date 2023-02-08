using System.Collections.Generic;
using System.Threading.Tasks;
using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Tests.Mocks;
using BuddyBackendApi.Infrastructure.AWSStubs.Services;
using Patenmatch.Infrastructure.ImageSharp;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services;

public class OrganizationServiceTest
{
    private record Deps(
        FakeOrganizationRepository OrganizationRepository,
        StubGeoResolveService GeoResolveService,
        FakeOrganizationLogoUploadService OrganizationLogoUploadService,
        IImageConvertScaleService ImageConvertScaleService
    );

    private static (OrganizationService, Deps) NewOrganizationService()
    {
        var deps = new Deps(new FakeOrganizationRepository(), new StubGeoResolveService(),
            new FakeOrganizationLogoUploadService(), new ImageSharpConvertScaleService());

        var organizationService = new OrganizationService(deps.OrganizationRepository, deps.GeoResolveService,
            deps.OrganizationLogoUploadService, deps.ImageConvertScaleService);

        return (organizationService, deps);
    }

    private static async Task<Organization> CreateAnyOrganization(OrganizationService organizationService)
    {
        return await organizationService.CreateOrganization(true, true,
            "Org", "test@example.com", "", new List<TargetGroup>(), 5, "");
    }

    [Fact]
    public async void ShouldChangeToGlobalOrganizationBackAndForth()
    {
        var (organizationService, deps) = NewOrganizationService();

        // Given an organization that is by default global
        var organization = await CreateAnyOrganization(organizationService);
        Assert.True(organization.IsGlobal());

        // When its location is changed to a specific location
        await organizationService.ChangeOrganizationLocation(organization.Id, "23564", 5.0);
        // Then it should not be global anymore
        Assert.False(organization.IsGlobal());

        // And when it is changed back to global
        await organizationService.ChangeOrganizationLocation(organization.Id, null, null);
        // Then it should be global
        Assert.True(organization.IsGlobal());
    }
}
