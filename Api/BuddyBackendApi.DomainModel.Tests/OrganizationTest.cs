using System.Collections.Generic;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

public class OrganizationTest
{
    [Fact]
    public void ShouldGlobalConstructedOrganizationBeGlobal()
    {
        var org = new Organization(true, "", "", new List<TargetGroup>() { }, 1);
        Assert.True(org.IsGlobal());
    }

    [Fact]
    public void ShouldGlobalConstructedOrganizationBeLocal()
    {
        var org = new Organization(true, "", "", new List<TargetGroup>() { },
            new GeoPosition(0, 0), "", 10, 1);
        Assert.False(org.IsGlobal());
    }
}
