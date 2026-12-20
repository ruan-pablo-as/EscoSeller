using EscoSeller.Application.Access;
using EscoSeller.Application.Customers;
using EscoSeller.Application.Products;
using EscoSeller.Infra.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EscoSeller.Infra.Data;

public static class InfraDataSetup
{
    /// <param name="readConnectionString">Read only when the database is first used, so the API starts without it
    /// in tests that never touch the database.</param>
    public static IServiceCollection AddInfraData(this IServiceCollection services, Func<string> readConnectionString)
    {
        services.AddDbContext<EscoSellerDbContext>(options => EscoSellerDbContext.Configure(options, readConnectionString()));
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserAccessReader, UserAccessReader>();
        return services;
    }
}
