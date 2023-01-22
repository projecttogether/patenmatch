using System.Collections.Generic;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

public class OrganizationTest
{
    [Fact]
    public void ShouldGlobalConstructedOrganizationBeGlobal()
    {
        var org = new Organization(true, true, "Org Name", "test@example.com", "http://example.com",
            new List<TargetGroup>() { }, 1, "Info text");
        Assert.True(org.IsGlobal());
    }

    [Fact]
    public void ShouldGlobalConstructedOrganizationBeLocal()
    {
        var org = new Organization(true, true, "Org Name", "test@example.com", "http://example.com",
            new List<TargetGroup>() { }, new GeoPosition(0, 0), "", 10, 1, "Info text");
        Assert.False(org.IsGlobal());
    }
}
