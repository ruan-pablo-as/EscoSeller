using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace EscoSeller.WebApi.Configuration;

/// <summary>
/// Validates the Supabase Auth access token of every request (docs/05, docs/07): signature with the project's public
/// keys (JWKS, downloaded and refreshed by the handler), issuer, audience and expiration. No secret is needed.
/// </summary>
public static class AuthenticationSetup
{
    public const string UserIdClaim = "sub";
    private const string AnonymousSignInClaim = "is_anonymous";
    private const string DefaultAudience = "authenticated";

    // Supabase signs with asymmetric keys. Accepting only these makes a token signed with a shared secret (HS256) useless.
    private static readonly string[] AcceptedAlgorithms = [SecurityAlgorithms.EcdsaSha256, SecurityAlgorithms.RsaSha256];

    // A key revoked in Supabase stops being accepted within an hour (the default is 12 h). Restarting the API applies it at once.
    private static readonly TimeSpan PublicKeysRefreshInterval = TimeSpan.FromHours(1);

    public static IServiceCollection AddSupabaseAuthentication(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var issuer = ReadIssuer(configuration, environment);
        var audience = configuration["Auth:Audience"] ?? DefaultAudience;

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.Authority = issuer;
            options.AutomaticRefreshInterval = PublicKeysRefreshInterval;
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = issuer,
                ValidAudience = audience,
                ValidAlgorithms = AcceptedAlgorithms,
                ClockSkew = TimeSpan.FromSeconds(30),
                NameClaimType = UserIdClaim,
            };
            options.Events = new JwtBearerEvents { OnTokenValidated = RejectAnonymousSignIns };
        });

        return services;
    }

    // The Auth URL of the project is also the token issuer: https://<project>.supabase.co/auth/v1
    private static string? ReadIssuer(IConfiguration configuration, IHostEnvironment environment)
    {
        var supabaseUrl = configuration["Supabase:Url"]?.TrimEnd('/');
        if (!string.IsNullOrWhiteSpace(supabaseUrl))
        {
            return $"{supabaseUrl}/auth/v1";
        }

        if (environment.IsProduction())
        {
            throw new InvalidOperationException("Defina a variável Supabase__Url (docs/05).");
        }

        return null;
    }

    // Anonymous sign-ins stay off in Supabase; this keeps them out even if someone turns them on by mistake.
    private static Task RejectAnonymousSignIns(TokenValidatedContext context)
    {
        var isAnonymous = context.Principal?.FindFirst(AnonymousSignInClaim)?.Value == "true";
        if (isAnonymous)
        {
            context.Fail("Login anônimo não é aceito.");
        }

        return Task.CompletedTask;
    }
}
