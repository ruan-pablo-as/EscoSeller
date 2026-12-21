using EscoSeller.WebApi.Configuration;
using EscoSeller.WebApi.Endpoints;
using EscoSeller.WebApi.Errors;

var builder = WebApplication.CreateBuilder(args);

var renderPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(renderPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{renderPort}");
}

builder.WebHost.LimitRequestBodies();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestBodyHandler>();
builder.Services.AddExceptionHandler<RuleViolationHandler>();
builder.Services.AddExceptionHandler<ConcurrentChangeHandler>();
builder.Services.AddJsonConventions();
builder.Services.AddHealthChecks();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddProxyForwardedHeaders();
builder.Services.AddDatabase(builder.Configuration, builder.Environment);
builder.Services.AddSupabaseAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddAccessPolicies();
builder.Services.AddProductImages(builder.Configuration, builder.Environment);
builder.Services.AddUseCases();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors(CorsSetup.FrontendPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/api/health").AllowAnonymous();
app.MapMeEndpoints();
app.MapAdminProductEndpoints();

await app.RunAsync();
