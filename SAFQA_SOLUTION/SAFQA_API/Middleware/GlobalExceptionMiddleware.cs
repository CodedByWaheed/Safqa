
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;

namespace SAFQA_API.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionMiddleware(RequestDelegate next,ILogger<GlobalExceptionMiddleware> logger,IWebHostEnvironment environment)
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
                "API exception. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                traceId,
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
                throw;

            var (statusCode, code, title) = exception switch
            {
                DuplicateResourceException =>(StatusCodes.Status409Conflict, ((ApiException)exception).Code, "The resource already exists"),

                ValidationException =>(StatusCodes.Status400BadRequest, ((ApiException)exception).Code, "The provided data is invalid"),

                ResourceNotFoundException =>(StatusCodes.Status404NotFound, ((ApiException)exception).Code, "The requested resource was not found"),

                BusinessRuleViolationException =>(StatusCodes.Status422UnprocessableEntity, ((ApiException)exception).Code, "Business rule violation"),

                InvalidStateTransitionException =>(StatusCodes.Status409Conflict, ((ApiException)exception).Code, "Invalid state transition"),

                ForbiddenOperationException =>(StatusCodes.Status403Forbidden, ((ApiException)exception).Code, "The operation is not allowed"),

                ConcurrencyConflictException =>(StatusCodes.Status409Conflict, ((ApiException)exception).Code, "A concurrency conflict occurred"),

                ResourceConflictException =>(StatusCodes.Status409Conflict, ((ApiException)exception).Code, "The requested operation conflicts with the current resource state"),

                SqlException sqlException => (StatusCodes.Status500InternalServerError,$"SQL_ERROR_{sqlException.Number}","Database operation failed"
    ),
                _ =>(StatusCodes.Status500InternalServerError, "INTERNAL_SERVER_ERROR", "An unexpected server error occurred.")
            };

            //var apiException = exception as ApiException;

            // dont forget to log the exception details for internal server errors in production
            //var detail = //exception.Message;
            //    apiException?.Message ?? (_environment.IsDevelopment()
            //        ? exception.Message
            //        : "An unexpected server error occurred.");
            var detail = exception switch
            {
                ApiException customException => customException.Message,

                SqlException sqlException => sqlException.Message,

                _ => _environment.IsDevelopment() ? exception.Message : "An unexpected server error occurred."
                //_ when _environment.IsDevelopment() => exception.Message,

                //_ => "An unexpected server error occurred."
            };

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = code,
                Detail = detail,
                Instance = context.Request.Path
            };

            //problem.Extensions["code"] = code;
            problem.Extensions["traceId"] = traceId;

            if (_environment.IsDevelopment())
            {
                problem.Extensions["exceptionType"] = exception.GetType().FullName;

                problem.Extensions["stackTrace"] = exception.StackTrace;
            }

            await context.Response.WriteAsJsonAsync(problem);
        }
        }
}
