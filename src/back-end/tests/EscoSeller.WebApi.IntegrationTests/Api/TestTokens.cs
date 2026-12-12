using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>
/// Plays the role of Supabase Auth in the tests: signs access tokens with its own EC P-256 key (ES256, like the real
/// project) and publishes that key to the API in place of the project's JWKS.
/// </summary>
internal static class TestTokens
{
    public const string SupabaseUrl = "https://test-project.supabase.example";
    public const string Issuer = SupabaseUrl + "/auth/v1";
    private const string Audience = "authenticated";

    // Supabase's default. An expired test token was also issued an hour before it expired, like a real one.
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

    private static readonly ECDsaSecurityKey SigningKey = CreateEcKey("test-signing-key");
    private static readonly ECDsaSecurityKey UnknownKey = CreateEcKey("unknown-key");

    /// <summary>What the API would download from the project's JWKS.</summary>
    public static OpenIdConnectConfiguration PublishedKeys()
    {
        var configuration = new OpenIdConnectConfiguration { Issuer = Issuer };
        configuration.SigningKeys.Add(SigningKey);
        return configuration;
    }

    public static string ValidFor(Guid authUserId) => Create(new TokenOptions(authUserId));

    public static string Create(TokenOptions options)
    {
        var claims = new List<Claim> { new("sub", options.AuthUserId.ToString()), new("role", "authenticated") };
        if (options.IsAnonymous)
        {
            claims.Add(new Claim("is_anonymous", "true", ClaimValueTypes.Boolean));
        }

        var expires = DateTime.UtcNow.Add(options.ExpiresIn);
        var issuedAt = expires - TokenLifetime;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = options.Issuer ?? Issuer,
            Audience = options.Audience ?? Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = issuedAt,
            NotBefore = issuedAt,
            Expires = expires,
            SigningCredentials = options.Signature switch
            {
                TestSignature.UnknownKey => new SigningCredentials(UnknownKey, SecurityAlgorithms.EcdsaSha256),
                TestSignature.SharedSecret => new SigningCredentials(
                    new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)), SecurityAlgorithms.HmacSha256),
                _ => new SigningCredentials(SigningKey, SecurityAlgorithms.EcdsaSha256),
            },
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private static ECDsaSecurityKey CreateEcKey(string keyId) =>
        new(ECDsa.Create(ECCurve.NamedCurves.nistP256)) { KeyId = keyId };
}

internal enum TestSignature
{
    ProjectKey,
    UnknownKey,
    SharedSecret,
}

internal sealed record TokenOptions(Guid AuthUserId)
{
    public string? Issuer { get; init; }
    public string? Audience { get; init; }
    public TimeSpan ExpiresIn { get; init; } = TimeSpan.FromMinutes(30);
    public TestSignature Signature { get; init; } = TestSignature.ProjectKey;
    public bool IsAnonymous { get; init; }
}
