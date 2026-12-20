namespace EscoSeller.Application;

public sealed record Page<T>(IReadOnlyList<T> Items, int TotalCount);
