using EscoSeller.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EscoSeller.WebApi.Errors;

/// <summary>Turns invalid input and broken business rules into a 400 with messages in pt-BR (docs/05).</summary>
public sealed class RuleViolationHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            ValidationException validation => new HttpValidationProblemDetails(GroupByField(validation)),
            DomainRuleException rule => new ProblemDetails { Detail = rule.Message },
            _ => null,
        };

        if (problem is null)
        {
            return false;
        }

        problem.Status = StatusCodes.Status400BadRequest;
        problem.Title = "Confira os dados informados.";
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problem, Exception = exception });
    }

    // Field names in camelCase, the same names the front-end sends.
    private static Dictionary<string, string[]> GroupByField(ValidationException validation) =>
        validation.Errors
            .GroupBy(error => System.Text.Json.JsonNamingPolicy.CamelCase.ConvertName(error.PropertyName))
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
}
