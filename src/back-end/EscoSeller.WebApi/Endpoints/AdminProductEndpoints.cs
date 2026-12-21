using System.Security.Claims;
using EscoSeller.Application;
using EscoSeller.Application.Products;
using EscoSeller.WebApi.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscoSeller.WebApi.Endpoints;

/// <summary>Catalog, photos and stock, only for the owner (ADM-01 to 05).</summary>
public static class AdminProductEndpoints
{
    private const long MaxImageRequestBytes = ProductImageFile.MaxUploadBytes + (1024 * 1024);

    public static IEndpointRouteBuilder MapAdminProductEndpoints(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/admin").RequireAuthorization(AuthorizationPolicies.AdminOnly);

        var products = admin.MapGroup("/products");
        products.MapGet("", ListAsync);
        products.MapPost("", CreateAsync);
        products.MapGet("/{productId:guid}", GetAsync);
        products.MapPut("/{productId:guid}", UpdateAsync);
        products.MapDelete("/{productId:guid}", RemoveAsync);
        products.MapPut("/{productId:guid}/status", ChangeStatusAsync);
        products.MapGet("/{productId:guid}/stock-movements", ListStockMovementsAsync);
        products.MapPost("/{productId:guid}/stock-adjustments", AdjustStockAsync);
        products.MapPost("/{productId:guid}/images", AddImageAsync)
            .WithMetadata(new RequestSizeLimitAttribute(MaxImageRequestBytes));
        products.MapPut("/{productId:guid}/images", ReorderImagesAsync);
        products.MapDelete("/{productId:guid}/images/{imageId:guid}", RemoveImageAsync);

        admin.MapPost("/stock/production", RegisterProductionAsync);
        return app;
    }

    private static async Task<IResult> ListAsync(ListProducts listProducts, CancellationToken cancellationToken) =>
        Results.Ok(await listProducts.ExecuteAsync(cancellationToken));

    private static async Task<IResult> GetAsync(Guid productId, GetProduct getProduct, CancellationToken cancellationToken) =>
        OkOrNotFound(await getProduct.ExecuteAsync(productId, cancellationToken));

    private static async Task<IResult> CreateAsync(SaveProductRequest request, CreateProduct createProduct, CancellationToken cancellationToken)
    {
        var product = await createProduct.ExecuteAsync(request, cancellationToken);
        return Results.Created($"/api/admin/products/{product.Id}", product);
    }

    private static async Task<IResult> UpdateAsync(
        Guid productId,
        SaveProductRequest request,
        UpdateProduct updateProduct,
        CancellationToken cancellationToken) =>
        OkOrNotFound(await updateProduct.ExecuteAsync(productId, request, cancellationToken));

    private static async Task<IResult> RemoveAsync(Guid productId, RemoveProduct removeProduct, CancellationToken cancellationToken) =>
        OkOrNotFound(await removeProduct.ExecuteAsync(productId, cancellationToken));

    private static async Task<IResult> ChangeStatusAsync(
        Guid productId,
        ChangeProductStatusRequest request,
        ChangeProductStatus changeProductStatus,
        CancellationToken cancellationToken) =>
        OkOrNotFound(await changeProductStatus.ExecuteAsync(productId, request, cancellationToken));

    private static async Task<IResult> ListStockMovementsAsync(
        Guid productId,
        int? page,
        int? pageSize,
        ListStockMovements listStockMovements,
        CancellationToken cancellationToken) =>
        OkOrNotFound(await listStockMovements.ExecuteAsync(productId, new PageRequest(page, pageSize), cancellationToken));

    private static async Task<IResult> AdjustStockAsync(
        Guid productId,
        AdjustStockRequest request,
        ClaimsPrincipal owner,
        AdjustStock adjustStock,
        CancellationToken cancellationToken)
    {
        var wasFound = await adjustStock.ExecuteAsync(owner.GetAuthUserId(), productId, request, cancellationToken);
        return wasFound ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> AddImageAsync(
        Guid productId,
        HttpRequest request,
        AddProductImage addProductImage,
        CancellationToken cancellationToken) =>
        OkOrNotFound(await addProductImage.ExecuteAsync(productId, request.Body, cancellationToken));

    private static async Task<IResult> ReorderImagesAsync(
        Guid productId,
        ReorderProductImagesRequest request,
        ReorderProductImages reorderProductImages,
        CancellationToken cancellationToken) =>
        OkOrNotFound(await reorderProductImages.ExecuteAsync(productId, request, cancellationToken));

    private static async Task<IResult> RemoveImageAsync(
        Guid productId,
        Guid imageId,
        RemoveProductImage removeProductImage,
        CancellationToken cancellationToken) =>
        OkOrNotFound(await removeProductImage.ExecuteAsync(productId, imageId, cancellationToken));

    private static async Task<IResult> RegisterProductionAsync(
        RegisterProductionRequest request,
        ClaimsPrincipal owner,
        RegisterProduction registerProduction,
        CancellationToken cancellationToken)
    {
        await registerProduction.ExecuteAsync(owner.GetAuthUserId(), request, cancellationToken);
        return Results.NoContent();
    }

    private static IResult OkOrNotFound<T>(T? result) => result is null ? Results.NotFound() : Results.Ok(result);
}
