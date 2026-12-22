using BloodHub.Application.DTOs.Doadores;
using BloodHub.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodHub.Presentation.Controllers;

[ApiController]
[Route("api/doadores")]
public sealed class DoadoresController(IDoadorService service) : ControllerBase
{
    private readonly IDoadorService _service = service;

    [HttpPost]
    public async Task<ActionResult<DoadorResponse>> Cadastrar([FromBody] DoadorRequest request)
    {
        var criado = await _service.CadastrarAsync(request);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
    }

    [HttpGet]
    public async Task<ActionResult<List<DoadorResponse>>> Listar(
        [FromQuery] bool? ativo,
        [FromQuery] string? cpf,
        [FromQuery] string? nome)
    {
        var lista = await _service.ListarAsync(ativo, cpf, nome);
        return Ok(lista);
    }

    [HttpGet("aptos-hoje")]
    public async Task<ActionResult<List<DoadorResponse>>> AptosHoje([FromServices] IDoacaoService doacaoService)
    {
        var lista = await doacaoService.ListarDoadoresAptosHojeAsync();
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoadorResponse>> BuscarPorId(int id)
    {
        var doador = await _service.BuscarPorIdAsync(id);
        return Ok(doador);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DoadorResponse>> Atualizar(int id, [FromBody] DoadorRequest request)
    {
        var atualizado = await _service.AtualizarAsync(id, request);
        return Ok(atualizado);
    }

    [HttpPatch("{id:int}/inativar")]
    public async Task<IActionResult> Inativar(int id)
    {
        await _service.InativarAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _service.ExcluirAsync(id);
        return NoContent();
    }
}
