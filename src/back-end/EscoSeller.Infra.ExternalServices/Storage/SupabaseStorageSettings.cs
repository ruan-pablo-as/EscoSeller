namespace EscoSeller.Infra.ExternalServices.Storage;

/// <param name="ProjectUrl">https://&lt;project&gt;.supabase.co, without the slash at the end.</param>
public sealed record SupabaseStorageSettings(string ProjectUrl)
{
    public const string ProductImagesBucket = "product-images";
}
