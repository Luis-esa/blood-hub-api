using System.Net;
using System.Text.Json;
using BloodHub.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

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

    private static (int status, string title, string detail, IReadOnlyList<string>? errors) Map(Exception ex)
    {
        switch (ex)
        {
            case ValidationException ve:
                return ((int)HttpStatusCode.BadRequest, "Erro de validação", ve.Message, ve.Errors);
            case NotFoundException:
                return ((int)HttpStatusCode.NotFound, "Recurso não encontrado", ex.Message, null);
            case ConflictException:
                return ((int)HttpStatusCode.Conflict, "Conflito", ex.Message, null);
            case BloodHub.Domain.Validation.DomainValidationException:
                return ((int)HttpStatusCode.BadRequest, "Erro de validação", ex.Message, new[] { ex.Message });
        }

        if (ex is DbUpdateException dbEx)
        {
            var mysql = FindMySqlException(dbEx);
            if (mysql is not null)
            {
                var translated = TranslateMySql(mysql);
                if (translated.conflict)
                    return ((int)HttpStatusCode.Conflict, "Conflito", translated.message, null);
                return ((int)HttpStatusCode.BadRequest, "Erro de persistência", translated.message, null);
            }

            if (IsFkRestriction(dbEx))
                return ((int)HttpStatusCode.Conflict, "Conflito",
                    "Não é possível excluir este doador pois ele possui doações registradas. Considere inativá-lo.", null);
        }

        return ((int)HttpStatusCode.InternalServerError, "Erro interno", "Ocorreu um erro inesperado.", null);
    }

    private static MySqlException? FindMySqlException(Exception ex)
    {
        for (Exception? e = ex; e is not null; e = e.InnerException)
            if (e is MySqlException my) return my;
        return null;
    }

    private static (string message, bool conflict) TranslateMySql(MySqlException ex)
    {
        if (ex.Number == 1062)
        {
            if (ex.Message.Contains("cpf", StringComparison.OrdinalIgnoreCase))
                return ("Já existe um doador cadastrado com este CPF.", true);
            return ("Registro duplicado. Já existe um registro com estes dados.", true);
        }
        if (ex.Number == 1451)
        {
            if (ex.Message.Contains("fk_doacoes_doador", StringComparison.OrdinalIgnoreCase))
                return ("Não é possível excluir este doador pois ele possui doações registradas. Considere inativá-lo.", true);
            return ("Não é possível excluir este registro pois ele está sendo referenciado por outros dados.", true);
        }
        if (ex.Number == 1452)
            return ("Referência inválida. O registro relacionado não foi encontrado.", false);
        if (ex.Number == 1406)
            return ("Um dos campos excede o tamanho máximo permitido.", false);
        return ($"Erro de banco de dados: {ex.Message}", false);
    }

    private static bool IsFkRestriction(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("1451", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_doacoes_doador", StringComparison.OrdinalIgnoreCase);
    }
}
