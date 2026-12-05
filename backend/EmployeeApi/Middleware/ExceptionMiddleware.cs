using Microsoft.AspNetCore.Mvc;
using EmployeeApi.Services;

namespace EmployeeApi.Middleware;

/// <summary>Converts exceptions into RFC 7807 ProblemDetails responses.</summary>
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (BusinessException ex)
        {
            await Write(ctx, ex.StatusCode, "Request could not be completed", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await Write(ctx, 500, "Server error", "An unexpected error occurred. Please try again later.");
        }
    }

    private static Task Write(HttpContext ctx, int status, string title, string detail)
    {
        ctx.Response.StatusCode = status;
        return ctx.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title, Detail = detail });
    }
}
