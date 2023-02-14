using System;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Tests.Fixtures;
using Xunit;

namespace BuddyBackendApi.ApplicationServices.Tests.Services;

public class TokenServiceTest
{
    private TokenService NewTokenService()
    {
        return new TokenService(new JwtOptions()
        {
            Secret = "tskgfdyf9a8se98tra9sdvfjawi3",
            Issuer = "PT",
        });
    }

    [Fact]
    public void ShouldDecodeSameDataAsEncoded()
    {
        var tokenService = NewTokenService();

        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
        var token = tokenService.EncodeToken(matchQuery, TimeSpan.FromHours(1));
        Assert.True(token.Length > 0);

        var decodedMatchQuery = tokenService.DecodeToken<MatchQuery>(token);
        Assert.Equal(matchQuery, decodedMatchQuery);
    }

    [Fact]
    public void TokenShouldNotBeTooLong()
    {
        // Maximum URL length is 2048 characters. Because names and emails might be slightly longer, 1500 characters
        // seems like a good boundary
        var tokenService = NewTokenService();
        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
        var token = tokenService.EncodeToken(matchQuery, TimeSpan.FromHours(1));
        Assert.InRange(token.Length, 0, 1500);
    }

    [Fact]
    public void ShouldHandleExpiredToken()
    {
        // Given a token service and an expired token for a match query
        var tokenService = NewTokenService();
        var matchQuery = OrganizationTestDataBuilder.NewMatchQuerySuccessfulMatchWithTestOrg1();
        var token = tokenService.EncodeToken(matchQuery, TimeSpan.FromHours(-1));

        var exceptionThrown = false;
        try
        {
            tokenService.DecodeToken<MatchQuery>(token);
        }
        catch (TokenExpiredException<MatchQuery> e)
        {
            exceptionThrown = true;
            Assert.Equal(matchQuery.Id, e.DataObject.Id);
        }

        Assert.True(exceptionThrown);
    }
}
