namespace EscoSeller.Domain.Settings;

/// <summary>The store configuration. There is exactly one row (Id = 1).</summary>
public sealed class StoreSettings
{
    public const short SingleRowId = 1;

    public short Id { get; private set; }

    /// <summary>The login of the owner, the only admin (D-43).</summary>
    public Guid? OwnerUserId { get; private set; }

    public string? PixKey { get; private set; }
    public string? PixMerchantName { get; private set; }
    public string? PixMerchantCity { get; private set; }

    /// <summary>The account holder name the bank shows before the customer pays (anti-fraud warning, RN-14).</summary>
    public string? PixHolderName { get; private set; }

    public string? WhatsappPhone { get; private set; }
    public string? ContactDisplayName { get; private set; }
    public string? AdminNotificationEmail { get; private set; }

    /// <summary>Delivery days that require contacting the owner first (RN-18). Default: Sunday, Monday and Saturday.</summary>
    public DayOfWeek[] RestrictedWeekdays { get; private set; } = [];

    public DateTimeOffset UpdatedAt { get; private set; }

    private StoreSettings()
    {
    }
}
