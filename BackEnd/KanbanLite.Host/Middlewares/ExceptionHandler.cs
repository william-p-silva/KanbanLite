using KanbanLite.SharedKernel.DTOs.API;
using KanbanLite.SharedKernel.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace KanbanLite.Host.Middlewares;

public class ExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ExceptionHandler> _logger;

    public ExceptionHandler(
        ILogger<ExceptionHandler> logger) => _logger = logger;


    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        var (statusCode, title, code, message) =
            GetStatusCodeAndMessage(exception);

        _logger.LogError(
            exception,
            "Ocorreu uma exceção. Code: {Code}",
            code);

        var problemDetails = ErrorResponse.Create(
            title, 
            code, 
            message, 
            httpContext.Request.Path);

        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Code, string Message)
        GetStatusCodeAndMessage(Exception exception)
    {
        return exception switch
        {
            BusinessRuleException ex =>(
                StatusCodes.Status400BadRequest,
                "Regra de negócio violada.",
                ex.Code,
                ex.Message),

            InvalidStateException ex => (
                StatusCodes.Status400BadRequest,
                "Estado inválido.",
                ex.Code,
                ex.Message),

            NotFoundException ex => (
                StatusCodes.Status409Conflict,
                "Recurso não encontrado.",
                ex.Code,
                ex.Message),

            AppException ex => (
                StatusCodes.Status404NotFound,
                "Recurso não encontrado.",
                ex.Code,
                ex.Message),

            UnauthorizedAccessException ex => (
                StatusCodes.Status404NotFound,
                "Acesso negado!",
                "Host.Auth",
                ex.Message),

            _ =>(
                StatusCodes.Status500InternalServerError,
                "Erro interno.",
                "internal_server_error",
                "Ocorreu um erro interno no servidor.")
        };
    }

}
