namespace EscoSeller.Application.Products;

public interface IProductImageConverter
{
    byte[]? ConvertToWebp(byte[] upload);
}
