using BloodHub.Application.DTOs.Relatorios;

namespace BloodHub.Application.Interfaces.Repositories;

public interface IRelatorioRepositorio
{
    Task<List<ResumoPorTipoSanguineoDto>> TotalPorTipoSanguineoAsync();
    Task<List<DoacoesPorMesDto>> DoacoesPorMesAsync();
}
