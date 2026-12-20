namespace EscoSeller.Domain;

public static class Money
{
    private const int DecimalPlaces = 2;

    /// <summary>False for amounts such as 12.505, which the database would round without any warning.</summary>
    public static bool IsInWholeCents(decimal amount) => decimal.Round(amount, DecimalPlaces) == amount;
}
