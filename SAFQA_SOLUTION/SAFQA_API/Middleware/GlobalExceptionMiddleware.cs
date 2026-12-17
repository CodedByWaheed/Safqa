using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace SAFQA_API.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            var traceId = context.TraceIdentifier;

            _logger.LogError(
                exception,
                "Unhandled API exception. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                traceId,
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = exception.GetType().FullName ?? exception.GetType().Name,
                Type = "UnhandledException",
                Detail = _environment.IsDevelopment()
                    ? exception.ToString()
                    : "An unexpected server error occurred.",
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = traceId;
            problem.Extensions["exceptionType"] =
                exception.GetType().FullName;

            if (exception is SqlException sqlException)
            {
                problem.Extensions["databaseErrorNumber"] =
                    sqlException.Number;
                problem.Extensions["databaseErrorState"] =
                    sqlException.State;
            }

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(problem));
        }
    }
}