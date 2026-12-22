using BloodHub.Application.Common;
using BloodHub.Application.DTOs.Doadores;
using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Application.Interfaces.Services;
using BloodHub.Domain.Validation;

namespace BloodHub.Application.Services;

public sealed class DoadorService(IDoadorRepositorio repositorio) : IDoadorService
{
    private readonly IDoadorRepositorio _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));

    public async Task<DoadorResponse> CadastrarAsync(DoadorRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var doador = request.ToEntity();
        var erros = doador.ValidarParaCadastro();
        if (erros.Count > 0)
            throw new ValidationException("Dados inválidos.", erros);

        doador.NormalizarCpf();

        var existente = await _repositorio.BuscarPorCpfAsync(doador.Cpf);
        if (existente is not null)
            throw new ConflictException($"Já existe um doador cadastrado com o CPF {doador.Cpf}.");

        await _repositorio.InserirAsync(doador);
        var criado = await _repositorio.BuscarPorIdAsync(doador.Id) ?? doador;
        return criado.ToResponse();
    }

    public async Task<List<DoadorResponse>> ListarAsync(bool? ativo = null, string? cpf = null, string? nome = null)
    {
        if (!string.IsNullOrWhiteSpace(cpf))
        {
            var normalizado = CpfValidator.Normalizar(cpf);
            var porCpf = await _repositorio.BuscarPorCpfAsync(normalizado);
            return porCpf is null ? [] : [porCpf.ToResponse()];
        }

        if (!string.IsNullOrWhiteSpace(nome))
        {
            var porNome = await _repositorio.BuscarPorNomeAsync(nome.Trim());
            return porNome.Where(d => ativo is null || d.Ativo == ativo.Value).Select(d => d.ToResponse()).ToList();
        }

        var lista = await _repositorio.ListarTodosAsync(ativo);
        return lista.Select(d => d.ToResponse()).ToList();
    }

    public async Task<DoadorResponse> BuscarPorIdAsync(int id)
    {
        if (id <= 0) throw new ValidationException("O ID do doador deve ser um número positivo.");
        var doador = await _repositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doador com ID {id} não encontrado.");
        return doador.ToResponse();
    }

    public async Task<DoadorResponse> AtualizarAsync(int id, DoadorRequest request)
    {
        if (id <= 0) throw new ValidationException("O ID do doador deve ser um número positivo.");
        ArgumentNullException.ThrowIfNull(request);

        var existente = await _repositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doador com ID {id} não encontrado.");

        var doador = request.ToEntity(id);
        var erros = doador.ValidarParaCadastro();
        if (erros.Count > 0)
            throw new ValidationException("Dados inválidos.", erros);

        doador.NormalizarCpf();
        var outroComMesmoCpf = await _repositorio.BuscarPorCpfAsync(doador.Cpf);
        if (outroComMesmoCpf is not null && outroComMesmoCpf.Id != id)
            throw new ConflictException($"Já existe outro doador cadastrado com o CPF {doador.Cpf}.");

        doador.CriadoEm = existente.CriadoEm;
        await _repositorio.AtualizarAsync(doador);
        var atualizado = await _repositorio.BuscarPorIdAsync(id) ?? doador;
        return atualizado.ToResponse();
    }

    public async Task InativarAsync(int id)
    {
        if (id <= 0) throw new ValidationException("O ID do doador deve ser um número positivo.");
        _ = await _repositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doador com ID {id} não encontrado.");
        await _repositorio.InativarAsync(id);
    }

    public async Task ExcluirAsync(int id)
    {
        if (id <= 0) throw new ValidationException("O ID do doador deve ser um número positivo.");
        _ = await _repositorio.BuscarPorIdAsync(id)
            ?? throw new NotFoundException($"Doador com ID {id} não encontrado.");
        await _repositorio.ExcluirAsync(id);
    }
}
