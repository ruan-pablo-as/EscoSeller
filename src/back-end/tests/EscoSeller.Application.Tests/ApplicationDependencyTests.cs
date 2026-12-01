using System.Reflection;

namespace EscoSeller.Application.Tests;

// docs/05: use cases talk to databases and external services only through interfaces (ports),
// implemented in the Infra projects.
public sealed class ApplicationDependencyTests
{
    private static readonly string[] ForbiddenDependencies =
    [
        "EscoSeller.Infra",
        "EscoSeller.WebApi",
        "Microsoft.AspNetCore",
        "Microsoft.EntityFrameworkCore",
        "Npgsql",
        "Supabase",
        "MailKit",
        "SkiaSharp",
        "PdfSharp",
        "MigraDoc",
        "QRCoder",
    ];

    [Fact]
    public void Application_DoesNotDependOnInfrastructureOrFrameworks()
    {
        var application = Assembly.Load("EscoSeller.Application");

        var dependencies = application.GetReferencedAssemblies().Select(reference => reference.Name ?? "");

        dependencies.ShouldNotContain(name => ForbiddenDependencies.Any(forbidden => name.StartsWith(forbidden, StringComparison.Ordinal)));
    }
}
