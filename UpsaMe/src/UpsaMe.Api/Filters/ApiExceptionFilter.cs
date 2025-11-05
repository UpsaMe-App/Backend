using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UpsaMe.UpsaMe.Domain.Exceptions;

namespace UpsaMe.UpsaMe.Api.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var exception = context.Exception;

        _logger.LogError(exception, "Unhandled exception caught by ApiExceptionFilter");

        var problem = new ProblemDetails
        {
            Title = "An unexpected error occurred.",
            Detail = exception.Message,
            Status = StatusCodes.Status500InternalServerError,
            Instance = context.HttpContext.Request.Path
        };

        // Si es un DomainException, devolvemos 422 (Unprocessable Entity)
        if (exception is DomainException domainEx)
        {
            problem.Title = "Domain validation error";
            problem.Status = StatusCodes.Status422UnprocessableEntity;
            problem.Detail = domainEx.Message;
        }

        context.Result = new ObjectResult(problem)
        {
            StatusCode = problem.Status
        };

        context.ExceptionHandled = true;
    }
}