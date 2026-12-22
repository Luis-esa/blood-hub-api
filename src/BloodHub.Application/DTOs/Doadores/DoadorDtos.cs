namespace BloodHub.Application.DTOs.Doadores;

public record DoadorRequest(
    string Nome,
    string Cpf,
    DateTime DataNascimento,
    string TipoSanguineo,
    string FatorRh,
    string Sexo,
    decimal Peso,
    string? Telefone,
    string? Email,
    string? Endereco,
    bool Ativo = true);

public record DoadorResponse(
    int Id,
    string Nome,
    string Cpf,
    DateTime DataNascimento,
    string TipoSanguineo,
    string FatorRh,
    string Sexo,
    decimal Peso,
    string? Telefone,
    string? Email,
    string? Endereco,
    bool Ativo,
    DateTime CriadoEm,
    DateTime AtualizadoEm);
