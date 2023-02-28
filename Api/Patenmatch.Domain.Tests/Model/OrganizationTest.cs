using System.Collections.Generic;
using Patenmatch.Domain.Model;
using Xunit;

namespace Patenmatch.Domain.Tests.Model;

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
            new List<TargetGroup>() { }, 1, "Info text");
        org.ChangeLocation(new GeoPosition(0, 0), "23564", 10);
        Assert.False(org.IsGlobal());
    }
}
