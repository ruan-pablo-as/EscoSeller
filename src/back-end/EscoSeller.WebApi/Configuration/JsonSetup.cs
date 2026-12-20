using System.Text.Json;
using System.Text.Json.Serialization;

namespace EscoSeller.WebApi.Configuration;

public static class JsonSetup
{
    /// <summary>Enums travel as snake_case text, the same values stored in the database (docs/05).</summary>
    public static readonly JsonStringEnumConverter SnakeCaseEnums = new(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false);

    public static IServiceCollection AddJsonConventions(this IServiceCollection services) =>
        services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(SnakeCaseEnums));
}
