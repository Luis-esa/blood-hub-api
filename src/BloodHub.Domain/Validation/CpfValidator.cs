using System.Text.RegularExpressions;

namespace BloodHub.Domain.Validation;

public static class CpfValidator
{
    public static bool Validar(string? cpf) => TentarNormalizar(cpf, out _);

    public static string Formatar(string? cpf) => Normalizar(cpf);

    public static string Normalizar(string? cpf)
    {
        if (!TentarNormalizar(cpf, out var normalizado))
            throw new DomainValidationException("CPF inválido. Informe 11 dígitos válidos, com ou sem pontuação.");
        return normalizado;
    }

    public static bool TentarNormalizar(string? cpf, out string normalizado)
    {
        normalizado = string.Empty;
        var entrada = cpf?.Trim();
        if (string.IsNullOrEmpty(entrada) ||
            !Regex.IsMatch(entrada, @"\A(?:[0-9]{11}|[0-9]{3}\.[0-9]{3}\.[0-9]{3}-[0-9]{2})\z"))
            return false;

        var digitos = entrada.Replace(".", string.Empty).Replace("-", string.Empty);
        if (digitos.All(digito => digito == digitos[0]))
            return false;

        for (var quantidade = 9; quantidade <= 10; quantidade++)
        {
            var soma = 0;
            for (var indice = 0; indice < quantidade; indice++)
                soma += (digitos[indice] - '0') * (quantidade + 1 - indice);

            var verificador = 11 - soma % 11;
            if (verificador >= 10)
                verificador = 0;
            if (digitos[quantidade] - '0' != verificador)
                return false;
        }

        normalizado = digitos;
        return true;
    }
}
