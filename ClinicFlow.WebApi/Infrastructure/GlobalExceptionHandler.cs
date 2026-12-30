using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog.Core;

namespace ClinicFlow.WebApi.Infrastructure;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // ‏لو اتنين عدلوا نفس السجل في نفس اللحظة بنرجع تعارض مش خطأ سيرفر.
        var isConflict = exception is DbUpdateConcurrencyException;
        var status = isConflict ? StatusCodes.Status409Conflict : StatusCodes.Status500InternalServerError;

        logger.LogError(exception, "Unhandled exception");
        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = isConflict ? "Concurrency conflict" : "Server error",
                Detail = isConflict ? "The record was modified. Please retry." : "An unexpected error occurred."
            }
        });
    }
}