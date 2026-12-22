using BloodHub.Application.Common;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace BloodHub.Infrastructure.Data;

internal static class DbExceptionTranslator
{
    public static async Task SaveChangesAsync(DbContext db)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw Translate(ex);
        }
    }

    private static AppException Translate(DbUpdateException ex)
    {
        var mysql = FindMySqlException(ex);
        if (mysql is not null)
        {
            var (message, isConflict) = TranslateMySql(mysql);
            return isConflict
                ? new ConflictException(message)
                : new PersistenceException(message);
        }

        if (IsFkRestriction(ex))
        {
            return new ConflictException(
                "Não é possível excluir este doador pois ele possui doações registradas. Considere inativá-lo.");
        }

        return new PersistenceException($"Erro de persistência: {ex.InnerException?.Message ?? ex.Message}");
    }

    private static MySqlException? FindMySqlException(Exception ex)
    {
        for (Exception? e = ex; e is not null; e = e.InnerException)
        {
            if (e is MySqlException my)
                return my;
        }
        return null;
    }

    private static (string message, bool isConflict) TranslateMySql(MySqlException ex)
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
