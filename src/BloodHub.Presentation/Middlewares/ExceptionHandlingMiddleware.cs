using System.Net;
using System.Text.Json;
using BloodHub.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BloodHub.Presentation.Middlewares;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex, logger);
        }
    }

    private static async Task HandleAsync(HttpContext context, Exception ex, ILogger logger)
    {
        var (status, title, detail, errors) = Map(ex);

        if (status >= 500)
            logger.LogError(ex, "Unhandled exception");
        else
            logger.LogWarning(ex, "Request failed: {Message}", ex.Message);

        if (context.Response.HasStarted)
            throw ex;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
        if (errors is not null)
            problem.Extensions["errors"] = errors;

        var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        await context.Response.WriteAsync(json);
    }

    private static (int status, string title, string detail, IReadOnlyList<string>? errors) Map(Exception ex) => ex switch
    {
        ValidationException ve => ((int)HttpStatusCode.BadRequest, "Erro de validação", ve.Message, ve.Errors),
        NotFoundException => ((int)HttpStatusCode.NotFound, "Recurso não encontrado", ex.Message, null),
        ConflictException => ((int)HttpStatusCode.Conflict, "Conflito", ex.Message, null),
        PersistenceException => ((int)HttpStatusCode.BadRequest, "Erro de persistência", ex.Message, null),
        BloodHub.Domain.Validation.DomainValidationException => ((int)HttpStatusCode.BadRequest, "Erro de validação", ex.Message, [ex.Message]),
        _ => ((int)HttpStatusCode.InternalServerError, "Erro interno", "Ocorreu um erro inesperado.", null)
    };
}
