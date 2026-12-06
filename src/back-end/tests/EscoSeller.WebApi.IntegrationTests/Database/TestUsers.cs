namespace EscoSeller.WebApi.IntegrationTests.Database;

internal static class TestUsers
{
    /// <summary>Fictitious login of the owner, the author (created_by) of what the owner registers. Same id as the seed.</summary>
    public static readonly Guid Owner = Guid.Parse("90000000-0000-0000-0000-000000000001");
}
