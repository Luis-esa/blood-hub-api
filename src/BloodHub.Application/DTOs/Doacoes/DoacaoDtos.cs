namespace BloodHub.Application.DTOs.Doacoes;

public record DoacaoRequest(
    int DoadorId,
    DateTime DataDoacao,
    decimal PesoKg,
    int VolumeMl,
    string? Status,
    string? MotivoRecusa,
    string? LocalColeta,
    string? Observacao);

public record DoadorResumoDto(int Id, string Nome, string Cpf, string TipoSanguineo, string FatorRh, string Sexo);

public record DoacaoResponse(
    int Id,
    int DoadorId,
    DateTime DataDoacao,
    decimal PesoKg,
    int VolumeMl,
    string Status,
    string? MotivoRecusa,
    string LocalColeta,
    string? Observacao,
    DateTime CriadoEm,
    DoadorResumoDto? Doador);

public record AvaliarElegibilidadeRequest(int DoadorId, DateTime DataDoacao, decimal PesoKg);

public record ResultadoElegibilidadeResponse(bool Apto, IReadOnlyList<string> MotivosRecusa);
