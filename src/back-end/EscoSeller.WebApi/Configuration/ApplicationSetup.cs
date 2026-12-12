using EscoSeller.Application.Customers;
using FluentValidation;

namespace EscoSeller.WebApi.Configuration;

/// <summary>Use cases and validators of the Application layer.</summary>
public static class ApplicationSetup
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IValidator<UpdateMyProfileRequest>, UpdateMyProfileValidator>();
        services.AddScoped<GetMyProfile>();
        services.AddScoped<UpdateMyProfile>();
        return services;
    }
}
