using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using BuddyBackendApi.DomainModel;
using Microsoft.IdentityModel.Tokens;

namespace BuddyBackendApi.ApplicationServices.Services;

/// <summary>
/// JWT encoding/decoding params
/// </summary>
public class JwtOptions
{
    public string Secret { get; init; } = null!;
    public string Issuer { get; init; } = null!;
    public int HoursValid { get; init; }
}

/// <summary>
/// Exception occuring when an invalid token was passed
/// </summary>
public class InvalidTokenException : ArgumentException
{
    public InvalidTokenException(string? message) : base(message)
    {}
}

/// <summary>
/// Thrown when a token is expired. This is a separate type to decouple from the JWT infrastructure
/// </summary>
public class TokenExpiredException : Exception
{
}

/// <summary>
/// Encodes/decodes a MatchQuery into a token that is self-contained and can be sent via email
/// and delay a match query to be executed when confirming the email
/// </summary>
public class MatchQueryTokenService
{
    private readonly JwtOptions _jwtOptions;

    public MatchQueryTokenService(JwtOptions jwtOptions)
    {
        _jwtOptions = jwtOptions;
    }

    /// <summary>
    /// Encodes a MatchQuery into a JWT token
    /// </summary>
    /// <param name="matchQuery">Match query you want to encode</param>
    /// <returns>Self-contained JWT token</returns>
    public string EncodeTokenForMatchQuery(MatchQuery matchQuery)
    {
        var claims = new List<Claim>()
        {
            new Claim("match_query", JsonSerializer.Serialize(matchQuery)),
        };

        var credentials = new SigningCredentials(MakeSecurityKey(), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwtOptions.Issuer, "User", claims,
            expires: DateTime.Now.AddHours(_jwtOptions.HoursValid), signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Decodes a MatchQuery from a JWT token
    /// </summary>
    /// <param name="token">JWT token</param>
    /// <returns>A MatchQuery</returns>
    /// <exception cref="InvalidTokenException">Thrown if token is invalid in some way</exception>
    public MatchQuery DecodeTokenForMatchQuery(string token)
    {
        var validationParams = new TokenValidationParameters()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = MakeSecurityKey(),
            ValidateLifetime = true,
            ValidateIssuer = true,
            ValidIssuer = _jwtOptions.Issuer,
            ValidateAudience = false,
        };

        try
        {
            var claims = new JwtSecurityTokenHandler().ValidateToken(token, validationParams, out var validatedToken);
            var matchQueryJson = claims.FindFirstValue("match_query");
            if (matchQueryJson == null)
                throw new InvalidTokenException("Token does not contain match_query");

            var matchQuery = JsonSerializer.Deserialize<MatchQuery>(matchQueryJson);
            if (matchQuery == null)
                throw new InvalidTokenException("Could not deserialize match_query JSON");

            return matchQuery;
        }
        catch (ArgumentException e)
        {
            throw new InvalidTokenException(e.Message);
        }
        catch (SecurityTokenExpiredException)
        {
            throw new TokenExpiredException();
        }
        catch (SecurityTokenValidationException e)
        {
            throw new InvalidTokenException(e.Message);
        }
    }

    private SymmetricSecurityKey MakeSecurityKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Secret));
    }
}
