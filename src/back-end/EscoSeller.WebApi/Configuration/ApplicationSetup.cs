using EscoSeller.Application.Customers;
using EscoSeller.Application.Products;
using FluentValidation;

namespace EscoSeller.WebApi.Configuration;

/// <summary>Use cases and validators of the Application layer.</summary>
public static class ApplicationSetup
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddCustomerUseCases();
        services.AddProductUseCases();
        return services;
    }

    private static void AddCustomerUseCases(this IServiceCollection services)
    {
        services.AddScoped<IValidator<UpdateMyProfileRequest>, UpdateMyProfileValidator>();
        services.AddScoped<GetMyProfile>();
        services.AddScoped<UpdateMyProfile>();
    }

    private static void AddProductUseCases(this IServiceCollection services)
    {
        services.AddScoped<IValidator<SaveProductRequest>, SaveProductValidator>();
        services.AddScoped<IValidator<ChangeProductStatusRequest>, ChangeProductStatusValidator>();
        services.AddScoped<IValidator<RegisterProductionRequest>, RegisterProductionValidator>();
        services.AddScoped<IValidator<AdjustStockRequest>, AdjustStockValidator>();
        services.AddScoped<IValidator<ReorderProductImagesRequest>, ReorderProductImagesValidator>();
        services.AddScoped<ListProducts>();
        services.AddScoped<GetProduct>();
        services.AddScoped<CreateProduct>();
        services.AddScoped<UpdateProduct>();
        services.AddScoped<ChangeProductStatus>();
        services.AddScoped<RemoveProduct>();
        services.AddScoped<RegisterProduction>();
        services.AddScoped<AdjustStock>();
        services.AddScoped<ListStockMovements>();
        services.AddScoped<AddProductImage>();
        services.AddScoped<RemoveProductImage>();
        services.AddScoped<ReorderProductImages>();
    }
}
