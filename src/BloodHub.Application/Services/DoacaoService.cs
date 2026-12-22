using BloodHub.Application.Common;
using BloodHub.Application.DTOs.Doacoes;
using BloodHub.Application.DTOs.Doadores;
using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Application.Interfaces.Services;
using BloodHub.Domain.Services;

namespace BloodHub.Application.Services;

public sealed class DoacaoService(
    IDoacaoRepositorio doacaoRepositorio,
    IDoadorRepositorio doadorRepositorio,
    IElegibilidadeService elegibilidadeService) : IDoacaoService
{
    private readonly IDoacaoRepositorio _doacaoRepositorio = doacaoRepositorio ?? throw new ArgumentNullException(nameof(doacaoRepositorio));
    private readonly IDoadorRepositorio _doadorRepositorio = doadorRepositorio ?? throw new ArgumentNullException(nameof(doadorRepositorio));
    private readonly IElegibilidadeService _elegibilidadeService = elegibilidadeService ?? throw new ArgumentNullException(nameof(elegibilidadeService));

    public async Task<DoacaoResponse> RegistrarAsync(DoacaoRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var doacao = request.ToEntity();
        doacao.NormalizarDados();

        var erros = doacao.Validar();
        if (erros.Count > 0)
            throw new ValidationException("Dados inválidos.", erros);

        var doador = await _doadorRepositorio.BuscarPorIdAsync(doacao.DoadorId)
            ?? throw new NotFoundException($"Doador com ID {doacao.DoadorId} não encontrado.");

        if (!doador.EstaAtivo())
            throw new ValidationException("Não é permitido registrar doações para um doador inativo.");

        await _doacaoRepositorio.InserirAsync(doacao);
        doacao.Doador = doador;
        return doacao.ToResponse();
    }

    public async Task<List<DoacaoResponse>> ListarAsync(int? doadorId = null, DateTime? inicio = null, DateTime? fim = null)
    {
        if (inicio.HasValue && fim.HasValue && inicio.Value.Date > fim.Value.Date)
            throw new ValidationException("A data inicial não pode ser superior à data final.");

        if (doadorId.HasValue && doadorId.Value <= 0)
            throw new ValidationException("O ID do doador deve ser positivo.");

        if (doadorId.HasValue)
        {
            _ = await _doadorRepositorio.BuscarPorIdAsync(doadorId.Value)
                ?? throw new NotFoundException($"Doador com ID {doadorId.Value} não encontrado.");
        }

        var lista = await _doacaoRepositorio.ListarComDoadorAsync(doadorId, inicio, fim);
        return lista.Select(d => d.ToResponse()).ToList();
    }

    public async Task<DoacaoResponse> BuscarPorIdAsync(int id)
    {
        if (id <= 0) throw new ValidationException("O identificador da doação deve ser positivo.");
        var doacao = await _doacaoRepositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doação com ID {id} não encontrada.");
        return doacao.ToResponse();
    }

    public async Task<DoacaoResponse> AtualizarAsync(int id, DoacaoRequest request)
    {
        if (id <= 0) throw new ValidationException("O identificador da doação deve ser positivo.");
        ArgumentNullException.ThrowIfNull(request);

        var existente = await _doacaoRepositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doação com ID {id} não encontrada para atualização.");

        var doacao = request.ToEntity(id);
        doacao.NormalizarDados();

        var erros = doacao.Validar();
        if (erros.Count > 0)
            throw new ValidationException("Dados inválidos.", erros);

        var doador = await _doadorRepositorio.BuscarPorIdAsync(doacao.DoadorId)
            ?? throw new NotFoundException($"Doador com ID {doacao.DoadorId} não encontrado.");

        doacao.CriadoEm = existente.CriadoEm;
        await _doacaoRepositorio.AtualizarAsync(doacao);
        doacao.Doador = doador;
        return doacao.ToResponse();
    }

    public async Task ExcluirAsync(int id)
    {
        if (id <= 0) throw new ValidationException("O identificador da doação deve ser positivo.");
        _ = await _doacaoRepositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doação com ID {id} não encontrada para exclusão.");
        await _doacaoRepositorio.ExcluirAsync(id);
    }

    public async Task<List<DoadorResponse>> ListarDoadoresAptosHojeAsync()
    {
        var todosDoadores = await _doadorRepositorio.ListarTodosAsync();
        var aptosHoje = new List<DoadorResponse>();

        foreach (var doador in todosDoadores.Where(d => d.EstaAtivo()))
        {
            var historico = await _doacaoRepositorio.ListarRealizadasDoDoadorAsync(doador.Id);
            var resultado = _elegibilidadeService.Verificar(doador, historico, DateTime.Today, doador.Peso);
            if (resultado.Apto)
                aptosHoje.Add(doador.ToResponse());
        }

        return aptosHoje;
    }

    public async Task<ResultadoElegibilidadeResponse> AvaliarElegibilidadeAsync(AvaliarElegibilidadeRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.DoadorId <= 0) throw new ValidationException("O ID do doador deve ser um número positivo.");

        var doador = await _doadorRepositorio.BuscarPorIdAsync(request.DoadorId)
            ?? throw new NotFoundException($"Doador com ID {request.DoadorId} não encontrado.");

        var historico = await _doacaoRepositorio.ListarRealizadasDoDoadorAsync(request.DoadorId);
        var resultado = _elegibilidadeService.Verificar(doador, historico, request.DataDoacao, request.PesoKg);
        return resultado.ToResponse();
    }
}
