namespace BloodHub.Domain.Entities;

public class Doador
{
    private static readonly string[] TiposSanguineosValidos = ["A", "B", "AB", "O"];

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string TipoSanguineo { get; set; } = string.Empty;
    public string FatorRh { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public decimal Peso { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Endereco { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }
    public List<Doacao> Doacoes { get; set; } = [];

    public int CalcularIdade(DateTime referencia)
    {
        var nascimento = DataNascimento.Date;
        var data = referencia.Date;
        if (nascimento == DateTime.MinValue.Date || nascimento > data)
            throw new Validation.DomainValidationException("Informe uma data de nascimento válida, que não seja futura.");

        var idade = data.Year - nascimento.Year;
        if (nascimento.AddYears(idade) > data)
            idade--;

        return idade;
    }

    public bool EstaAtivo() => Ativo;

    public List<string> ValidarParaCadastro()
    {
        var erros = new List<string>();
        var nome = Nome?.Trim() ?? string.Empty;

        if (nome.Length == 0)
            erros.Add("O nome é obrigatório.");
        else if (nome.Length > 120)
            erros.Add("O nome deve ter no máximo 120 caracteres.");

        if (!Validation.CpfValidator.Validar(Cpf))
            erros.Add("CPF inválido. Informe 11 dígitos válidos, com ou sem pontuação.");

        if (DataNascimento == default)
            erros.Add("A data de nascimento é obrigatória.");
        else if (DataNascimento.Date > DateTime.Today)
            erros.Add("A data de nascimento não pode ser futura.");
        else if (DataNascimento.Year < 1000)
            erros.Add("A data de nascimento deve ser a partir de 01/01/1000.");

        var tipo = TipoSanguineo?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!TiposSanguineosValidos.Contains(tipo, StringComparer.Ordinal))
            erros.Add("Tipo sanguíneo inválido. Use A, B, AB ou O.");

        var fatorRh = FatorRh?.Trim();
        if (fatorRh is not ("+" or "-"))
            erros.Add("Fator Rh inválido. Use + ou -.");

        if (Sexo?.Trim().ToUpperInvariant() is not ("M" or "F"))
            erros.Add("Sexo inválido. Use M ou F.");

        if (Peso <= 0 || Peso > 999.99m)
            erros.Add("O peso deve ser maior que zero e caber no limite de armazenamento.");

        if (!string.IsNullOrWhiteSpace(Telefone) && Telefone.Trim().Length > 20)
            erros.Add("O telefone deve ter no máximo 20 caracteres.");

        if (!string.IsNullOrWhiteSpace(Email))
        {
            var email = Email.Trim();
            if (email.Length > 150 || !System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                erros.Add("E-mail inválido ou maior que 150 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(Endereco) && Endereco.Trim().Length > 255)
            erros.Add("O endereço deve ter no máximo 255 caracteres.");

        return erros;
    }
}
