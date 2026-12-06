using EscoSeller.Domain.Settings;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class StoreSettingsConfiguration : IEntityTypeConfiguration<StoreSettings>
{
    // Limits of the static Pix BR Code (EMV) for the merchant name and city fields.
    private const int PixMerchantNameMaxLength = 25;
    private const int PixMerchantCityMaxLength = 15;

    // Sunday, Monday and Saturday (DayOfWeek numbers), RN-18.
    private const string DefaultRestrictedWeekdays = "'{0,1,6}'";

    public void Configure(EntityTypeBuilder<StoreSettings> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_store_settings_single_row", $"id = {StoreSettings.SingleRowId}");
            table.HasCheckConstraint(
                "ck_store_settings_restricted_weekdays_valid",
                "restricted_weekdays <@ array[0, 1, 2, 3, 4, 5, 6]");
        });

        builder.Property(settings => settings.Id).ValueGeneratedNever();
        builder.Property(settings => settings.PixMerchantName).HasMaxLength(PixMerchantNameMaxLength);
        builder.Property(settings => settings.PixMerchantCity).HasMaxLength(PixMerchantCityMaxLength);
        builder.Property(settings => settings.RestrictedWeekdays).HasDefaultValueSql(DefaultRestrictedWeekdays);
        builder.Property(settings => settings.UpdatedAt).DefaultsToNow();
    }
}
