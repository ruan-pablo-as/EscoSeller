namespace EscoSeller.Application.Products;

public sealed record ReorderProductImagesRequest(IReadOnlyList<Guid>? ImageIds);
