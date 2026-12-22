using BloodHub.Application.DTOs.Relatorios;
using BloodHub.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodHub.Presentation.Controllers;

[ApiController]
[Route("api/relatorios")]
public sealed class RelatoriosController(IRelatorioService service) : ControllerBase
{
    private readonly IRelatorioService _service = service;

    [HttpGet("total-por-tipo-sanguineo")]
    public async Task<ActionResult<List<ResumoPorTipoSanguineoDto>>> TotalPorTipoSanguineo()
    {
        var dados = await _service.ObterTotalPorTipoSanguineoAsync();
        return Ok(dados);
    }

    [HttpGet("doacoes-por-mes")]
    public async Task<ActionResult<List<DoacoesPorMesDto>>> DoacoesPorMes()
    {
        var dados = await _service.ObterDoacoesPorMesAsync();
        return Ok(dados);
    }
}
