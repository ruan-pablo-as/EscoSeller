namespace EscoSeller.Application;

/// <summary>Which part of a long list to read. Values outside the limits are brought back to them.</summary>
public sealed record PageRequest
{
    public const int DefaultSize = 20;
    public const int MaxSize = 100;

    // Keeps ItemsToSkip inside an int, whatever page number arrives in the URL.
    private const int MaxNumber = 1_000_000;

    public int Number { get; }
    public int Size { get; }
    public int ItemsToSkip => (Number - 1) * Size;

    public PageRequest(int? number, int? size)
    {
        Number = Math.Clamp(number ?? 1, 1, MaxNumber);
        Size = Math.Clamp(size ?? DefaultSize, 1, MaxSize);
    }
}
