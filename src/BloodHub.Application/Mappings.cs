using BloodHub.Application.DTOs.Doacoes;
using BloodHub.Application.DTOs.Doadores;
using BloodHub.Domain.Entities;
using BloodHub.Domain.Validation;
using BloodHub.Domain.ValueObjects;

namespace BloodHub.Application;

internal static class Mappings
{
    public static Doador ToEntity(this DoadorRequest r, int? id = null) => new()
    {
        Id = id ?? 0,
        Nome = r.Nome?.Trim() ?? string.Empty,
        Cpf = r.Cpf ?? string.Empty,
        DataNascimento = r.DataNascimento,
        TipoSanguineo = r.TipoSanguineo?.Trim().ToUpperInvariant() ?? string.Empty,
        FatorRh = r.FatorRh?.Trim() ?? string.Empty,
        Sexo = r.Sexo?.Trim().ToUpperInvariant() ?? string.Empty,
        Peso = r.Peso,
        Telefone = string.IsNullOrWhiteSpace(r.Telefone) ? null : r.Telefone.Trim(),
        Email = string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim(),
        Endereco = string.IsNullOrWhiteSpace(r.Endereco) ? null : r.Endereco.Trim(),
        Ativo = r.Ativo
    };

    public static DoadorResponse ToResponse(this Doador d) => new(
        d.Id, d.Nome, d.Cpf, d.DataNascimento, d.TipoSanguineo, d.FatorRh, d.Sexo,
        d.Peso, d.Telefone, d.Email, d.Endereco, d.Ativo, d.CriadoEm, d.AtualizadoEm);

    public static Doacao ToEntity(this DoacaoRequest r, int? id = null) => new()
    {
        Id = id ?? 0,
        DoadorId = r.DoadorId,
        DataDoacao = r.DataDoacao,
        PesoKg = r.PesoKg,
        VolumeMl = r.VolumeMl,
        Status = string.IsNullOrWhiteSpace(r.Status) ? "Realizada" : r.Status.Trim(),
        MotivoRecusa = r.MotivoRecusa,
        LocalColeta = r.LocalColeta ?? string.Empty,
        Observacao = r.Observacao
    };

    public static DoacaoResponse ToResponse(this Doacao d) => new(
        d.Id, d.DoadorId, d.DataDoacao, d.PesoKg, d.VolumeMl, d.Status, d.MotivoRecusa,
        d.LocalColeta, d.Observacao, d.CriadoEm,
        d.Doador is null ? null : new DoadorResumoDto(d.Doador.Id, d.Doador.Nome, d.Doador.Cpf, d.Doador.TipoSanguineo, d.Doador.FatorRh, d.Doador.Sexo));

    public static ResultadoElegibilidadeResponse ToResponse(this ResultadoElegibilidade r) => new(r.Apto, r.MotivosRecusa);

    public static void NormalizarCpf(this Doador d)
    {
        d.Cpf = CpfValidator.Normalizar(d.Cpf);
    }
}
