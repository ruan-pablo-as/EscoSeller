using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Conventions;

internal static class EntityConfigurationExtensions
{
    private const string GenerateUuid = "gen_random_uuid()";
    private const string CurrentTime = "now()";
    private const int MoneyPrecision = 10;
    private const int MoneyScale = 2;

    public static PropertyBuilder<Guid> GeneratedByDatabase(this PropertyBuilder<Guid> id) =>
        id.HasDefaultValueSql(GenerateUuid);

    /// <summary>The domain creates the id, so a new row can be found before it is saved. SQL inserts still get one.</summary>
    public static PropertyBuilder<Guid> CreatedByTheDomain(this PropertyBuilder<Guid> id) =>
        id.GeneratedByDatabase().ValueGeneratedNever();

    public static PropertyBuilder<DateTimeOffset> DefaultsToNow(this PropertyBuilder<DateTimeOffset> timestamp) =>
        timestamp.HasDefaultValueSql(CurrentTime);

    /// <summary>numeric(10,2): money is never float/double.</summary>
    public static PropertyBuilder<decimal> IsMoney(this PropertyBuilder<decimal> amount) =>
        amount.HasPrecision(MoneyPrecision, MoneyScale);

    public static PropertyBuilder<TEnum> StoredAsSnakeCaseText<TEnum>(this PropertyBuilder<TEnum> property)
        where TEnum : struct, Enum =>
        property.HasConversion(new SnakeCaseEnumConverter<TEnum>());

    /// <summary>Check constraint that accepts only the values of the enum: status in ('active', 'inactive', ...).</summary>
    public static void HasAllowedValues<TEnum>(this TableBuilder table, string constraintName, string column)
        where TEnum : struct, Enum =>
        table.HasCheckConstraint(constraintName, $"{column} in ({SnakeCase.SqlValuesOf<TEnum>()})");
}
