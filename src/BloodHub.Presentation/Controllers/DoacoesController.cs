using BloodHub.Application.DTOs.Doacoes;
using BloodHub.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodHub.Presentation.Controllers;

[ApiController]
[Route("api/doacoes")]
public sealed class DoacoesController(IDoacaoService service) : ControllerBase
{
    private readonly IDoacaoService _service = service;

    [HttpPost]
    public async Task<ActionResult<DoacaoResponse>> Registrar([FromBody] DoacaoRequest request)
    {
        var criada = await _service.RegistrarAsync(request);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criada.Id }, criada);
    }

    [HttpPost("avaliar-elegibilidade")]
    public async Task<ActionResult<ResultadoElegibilidadeResponse>> AvaliarElegibilidade([FromBody] AvaliarElegibilidadeRequest request)
    {
        var resultado = await _service.AvaliarElegibilidadeAsync(request);
        return Ok(resultado);
    }

    [HttpGet]
    public async Task<ActionResult<List<DoacaoResponse>>> Listar(
        [FromQuery] int? doadorId,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim)
    {
        var lista = await _service.ListarAsync(doadorId, dataInicio, dataFim);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoacaoResponse>> BuscarPorId(int id)
    {
        var doacao = await _service.BuscarPorIdAsync(id);
        return Ok(doacao);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DoacaoResponse>> Atualizar(int id, [FromBody] DoacaoRequest request)
    {
        var atualizada = await _service.AtualizarAsync(id, request);
        return Ok(atualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _service.ExcluirAsync(id);
        return NoContent();
    }
}
