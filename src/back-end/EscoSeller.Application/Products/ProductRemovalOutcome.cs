namespace EscoSeller.Application.Products;

public enum ProductRemovalOutcome
{
    Deleted,

    /// <summary>It is in the history of some customer, so it was only taken out of the store.</summary>
    Discontinued,
}
