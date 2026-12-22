using BloodHub.Application.DTOs.Relatorios;
using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Application.Interfaces.Services;

namespace BloodHub.Application.Services;

public sealed class RelatorioService(IRelatorioRepositorio relatorioRepositorio) : IRelatorioService
{
    private readonly IRelatorioRepositorio _relatorioRepositorio =
        relatorioRepositorio ?? throw new ArgumentNullException(nameof(relatorioRepositorio));

    public Task<List<ResumoPorTipoSanguineoDto>> ObterTotalPorTipoSanguineoAsync()
        => _relatorioRepositorio.TotalPorTipoSanguineoAsync();

    public Task<List<DoacoesPorMesDto>> ObterDoacoesPorMesAsync()
        => _relatorioRepositorio.DoacoesPorMesAsync();
}
