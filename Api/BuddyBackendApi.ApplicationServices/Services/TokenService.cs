using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace BuddyBackendApi.ApplicationServices.Services;

/// <summary>
/// JWT encoding/decoding params
/// </summary>
public class JwtOptions
{
    public string Secret { get; init; } = null!;
    public string Issuer { get; init; } = null!;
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
/// Encodes/decodes an object into a token that is self-contained and can be sent via email
/// and delay the request to be executed when confirming the email
/// </summary>
public class TokenService
{
    private readonly JwtOptions _jwtOptions;

    public TokenService(JwtOptions jwtOptions)
    {
        _jwtOptions = jwtOptions;
    }

    /// <summary>
    /// Encodes a data object into a JWT token
    /// </summary>
    /// <param name="data">Data object you want to encode</param>
    /// <param name="validFor">The lifetime of the token</param>
    /// <returns>Self-contained JWT token</returns>
    public string EncodeToken(object data, TimeSpan validFor)
    {
        var claims = new List<Claim>()
        {
            new Claim("data", JsonSerializer.Serialize(data)),
        };

        var credentials = new SigningCredentials(MakeSecurityKey(), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwtOptions.Issuer, "User", claims,
            expires: DateTime.Now.Add(validFor), signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Decodes a data object from a JWT token
    /// </summary>
    /// <param name="token">JWT token</param>
    /// <returns>A data object of type T</returns>
    /// <exception cref="InvalidTokenException">Thrown if token is invalid in some way</exception>
    public T DecodeToken<T>(string token)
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
            var dataJson = claims.FindFirstValue("data")
                ?? claims.FindFirstValue("match_query"); // we need to keep this to maintain backwards compatibility, this can be removed in the next release though
            if (dataJson == null)
                throw new InvalidTokenException("Token does not contain data");

            var data = JsonSerializer.Deserialize<T>(dataJson);
            if (data == null)
                throw new InvalidTokenException("Could not deserialize data JSON");

            return data;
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
