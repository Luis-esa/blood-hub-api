using BloodHub.Application.DTOs.Relatorios;

namespace BloodHub.Application.Interfaces.Services;

public interface IRelatorioService
{
    Task<List<ResumoPorTipoSanguineoDto>> ObterTotalPorTipoSanguineoAsync();
    Task<List<DoacoesPorMesDto>> ObterDoacoesPorMesAsync();
}
