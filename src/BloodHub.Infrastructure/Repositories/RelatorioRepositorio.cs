using BloodHub.Application.DTOs.Relatorios;
using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BloodHub.Infrastructure.Repositories;

public sealed class RelatorioRepositorio(BloodHubDbContext db) : IRelatorioRepositorio
{
    private readonly BloodHubDbContext _db = db;

    public async Task<List<ResumoPorTipoSanguineoDto>> TotalPorTipoSanguineoAsync()
    {
        return await _db.Doacoes.AsNoTracking()
            .Where(d => d.Status == "Realizada")
            .GroupBy(d => new { d.Doador!.TipoSanguineo, d.Doador!.FatorRh })
            .Select(g => new
            {
                TipoSanguineo = g.Key.TipoSanguineo + g.Key.FatorRh,
                TotalDoacoes = g.Count(),
                VolumeTotalMl = g.Sum(x => (long)x.VolumeMl)
            })
            .OrderByDescending(x => x.TotalDoacoes)
            .ThenBy(x => x.TipoSanguineo)
            .Select(x => new ResumoPorTipoSanguineoDto(x.TipoSanguineo, x.TotalDoacoes, x.VolumeTotalMl))
            .ToListAsync();
    }

    public async Task<List<DoacoesPorMesDto>> DoacoesPorMesAsync()
    {
        return await _db.Doacoes.AsNoTracking()
            .Where(d => d.Status == "Realizada")
            .GroupBy(d => new { Ano = d.DataDoacao.Year, Mes = d.DataDoacao.Month })
            .Select(g => new DoacoesPorMesDto(
                g.Key.Ano,
                g.Key.Mes,
                g.Count(),
                g.Sum(x => (long)x.VolumeMl)))
            .OrderByDescending(x => x.Ano)
            .ThenByDescending(x => x.Mes)
            .ToListAsync();
    }
}
