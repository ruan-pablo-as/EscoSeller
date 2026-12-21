namespace EscoSeller.Domain.Products;

/// <summary>One entry of the stock "statement": the sum of all changes is the product stock (RN-23).</summary>
public sealed class StockMovement
{
    /// <summary>Far above any real batch: it only stops a typing mistake.</summary>
    public const int MaxQuantity = 10_000;
    public const int NotesMaxLength = 200;

    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }

    /// <summary>Signed: +24 when the week's production arrives, -2 when an order is confirmed.</summary>
    public int QuantityChange { get; private set; }

    public StockMovementReason Reason { get; private set; }
    public Guid? OrderId { get; private set; }

    /// <summary>Not linked to any customer, so a customer name written here would survive the deletion of the account (RN-19).</summary>
    public string? Notes { get; private set; }

    public Guid CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private StockMovement()
    {
    }

    /// <summary>Created by <see cref="Product"/>, which knows whether the movement is allowed.</summary>
    internal StockMovement(Guid productId, int quantityChange, StockMovementReason reason, Guid createdBy, string? notes = null)
    {
        if (quantityChange is > MaxQuantity or < -MaxQuantity)
        {
            throw new DomainRuleException($"Use no máximo {MaxQuantity} unidades por lançamento.");
        }

        var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (trimmedNotes?.Length > NotesMaxLength)
        {
            throw new DomainRuleException($"Use no máximo {NotesMaxLength} caracteres na observação.");
        }

        if (trimmedNotes is not null && SingleLineText.HasInvalidCharacters(trimmedNotes))
        {
            throw new DomainRuleException("A observação tem caracteres inválidos.");
        }

        ProductId = productId;
        QuantityChange = quantityChange;
        Reason = reason;
        CreatedBy = createdBy;
        Notes = trimmedNotes;
    }
}
