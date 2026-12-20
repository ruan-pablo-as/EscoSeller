namespace EscoSeller.Application.Products;

/// <summary>What happened to the product the owner removed (RN-03).</summary>
public sealed record ProductRemoval(ProductRemovalOutcome Outcome);
