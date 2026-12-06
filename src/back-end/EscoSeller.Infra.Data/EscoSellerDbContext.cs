using EscoSeller.Domain.Customers;
using EscoSeller.Domain.Finance;
using EscoSeller.Domain.Orders;
using EscoSeller.Domain.Products;
using EscoSeller.Domain.Settings;
using Microsoft.EntityFrameworkCore;

namespace EscoSeller.Infra.Data;

public sealed class EscoSellerDbContext(DbContextOptions<EscoSellerDbContext> options) : DbContext(options)
{
    public const string ProductCodeSequence = "product_code_seq";

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Credit> Credits => Set<Credit>();
    public DbSet<PaymentReceipt> PaymentReceipts => Set<PaymentReceipt>();
    public DbSet<StoreSettings> StoreSettings => Set<StoreSettings>();

    /// <summary>The single place where the database connection is configured (API, dotnet-ef tool and tests).</summary>
    public static void Configure(DbContextOptionsBuilder options, string connectionString)
    {
        options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>(ProductCodeSequence);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EscoSellerDbContext).Assembly);
    }
}
