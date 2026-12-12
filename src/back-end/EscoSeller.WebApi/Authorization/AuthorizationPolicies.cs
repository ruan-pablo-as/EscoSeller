namespace EscoSeller.WebApi.Authorization;

public static class AuthorizationPolicies
{
    /// <summary>The login is the owner, the only admin (store_settings.owner_user_id).</summary>
    public const string AdminOnly = nameof(AdminOnly);

    /// <summary>The login has a customer that was not anonymized.</summary>
    public const string CustomerOnly = nameof(CustomerOnly);
}
