namespace BloodHub.Application.DTOs.Relatorios;

public record ResumoPorTipoSanguineoDto(string TipoSanguineo, int TotalDoacoes, long VolumeTotalMl);

public record DoacoesPorMesDto(int Ano, int Mes, int TotalDoacoes, long VolumeTotalMl);
