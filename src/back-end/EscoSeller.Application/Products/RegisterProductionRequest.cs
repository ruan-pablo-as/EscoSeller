namespace EscoSeller.Application.Products;

/// <summary>The week's production: how many units of each product were made (ADM-04).</summary>
public sealed record RegisterProductionRequest(IReadOnlyList<ProducedItem>? Items);
