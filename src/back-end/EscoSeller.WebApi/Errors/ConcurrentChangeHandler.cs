using EscoSeller.Application;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EscoSeller.WebApi.Errors;

/// <summary>
/// The record changed in the meantime: a 409 instead of undoing the other change (docs/04). Either the person opened the
/// page before that change (<see cref="ConcurrentChangeException"/>) or both requests arrived together
/// (<see cref="DbUpdateConcurrencyException"/>).
/// </summary>
public sealed class ConcurrentChangeHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not (ConcurrentChangeException or DbUpdateConcurrencyException))
        {
            return false;
        }

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Os dados mudaram.",
            Detail = "Os dados mudaram depois que você abriu esta página. Recarregue e confira antes de salvar.",
        };
        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problem, Exception = exception });
    }
}
