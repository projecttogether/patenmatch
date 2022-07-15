using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.Services;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.DomainServices.Tests.Services;

public class MatchQueryTokenServiceTest
{
    private MatchQueryTokenService NewMatchQueryTokenService()
    {
        return new MatchQueryTokenService(new JwtOptions()
        {
            Secret = "tskgfdyf9a8se98tra9sdvfjawi3",
            Issuer = "PT",
            HoursValid = 1,
        });
    }

    [Fact]
    public void ShouldDecodeSameDataAsEncoded()
    {
        var matchQueryService = NewMatchQueryTokenService();

        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatch();
        var token = matchQueryService.EncodeTokenForMatchQuery(matchQuery);
        Assert.True(token.Length > 0);

        var decodedMatchQuery = matchQueryService.DecodeTokenForMatchQuery(token);
        Assert.Equal(matchQuery, decodedMatchQuery);
    }

    [Fact]
    public void TokenShouldNotBeTooLong()
    {
        // Maximum URL length is 2048 characters. Because names and emails might be slightly longer, 1500 characters
        // seems like a good boundary
        var matchQueryService = NewMatchQueryTokenService();
        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatch();
        var token = matchQueryService.EncodeTokenForMatchQuery(matchQuery);
        Assert.InRange(token.Length, 0, 1500);
    }
}
