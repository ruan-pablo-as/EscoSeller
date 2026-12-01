using System.Reflection;

namespace EscoSeller.Domain.Tests;

// docs/05: the Domain knows nothing about databases, HTTP, external services or the other layers.
public sealed class DomainDependencyTests
{
    private static readonly string[] ForbiddenDependencies =
    [
        "EscoSeller.",
        "Microsoft.AspNetCore",
        "Microsoft.EntityFrameworkCore",
        "Npgsql",
        "Supabase",
    ];

    [Fact]
    public void Domain_DoesNotDependOnOtherLayersOrFrameworks()
    {
        var domain = Assembly.Load("EscoSeller.Domain");

        var dependencies = domain.GetReferencedAssemblies().Select(reference => reference.Name ?? "");

        dependencies.ShouldNotContain(name => ForbiddenDependencies.Any(forbidden => name.StartsWith(forbidden, StringComparison.Ordinal)));
    }
}
