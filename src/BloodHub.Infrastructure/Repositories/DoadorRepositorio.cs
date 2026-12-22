using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Domain.Entities;
using BloodHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BloodHub.Infrastructure.Repositories;

public sealed class DoadorRepositorio(BloodHubDbContext db) : IDoadorRepositorio
{
    private readonly BloodHubDbContext _db = db;

    public async Task<int> InserirAsync(Doador doador)
    {
        _db.Doadores.Add(doador);
        await _db.SaveChangesAsync();
        return doador.Id;
    }

    public async Task<List<Doador>> ListarTodosAsync(bool? ativo = null)
    {
        IQueryable<Doador> query = _db.Doadores.AsNoTracking();
        if (ativo.HasValue)
            query = query.Where(d => d.Ativo == ativo.Value);
        return await query.OrderBy(d => d.Nome).ThenBy(d => d.Id).ToListAsync();
    }

    public Task<Doador?> BuscarPorIdAsync(int id)
        => _db.Doadores.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);

    public Task<Doador?> BuscarPorCpfAsync(string cpf)
        => _db.Doadores.AsNoTracking().FirstOrDefaultAsync(d => d.Cpf == cpf);

    public async Task<List<Doador>> BuscarPorNomeAsync(string nome)
    {
        var trecho = (nome ?? string.Empty).Trim();
        // Preserve case-insensitive contains semantics; EF translates to LIKE.
        var pattern = $"%{EscapeLike(trecho)}%";
        return await _db.Doadores.AsNoTracking()
            .Where(d => EF.Functions.Like(d.Nome, pattern, "\\"))
            .OrderBy(d => d.Nome).ThenBy(d => d.Id)
            .ToListAsync();
    }

    public async Task<bool> AtualizarAsync(Doador doador)
    {
        var existente = await _db.Doadores.FirstOrDefaultAsync(d => d.Id == doador.Id);
        if (existente is null) return false;

        _db.Entry(existente).CurrentValues.SetValues(new
        {
            doador.Nome,
            doador.Cpf,
            doador.DataNascimento,
            doador.TipoSanguineo,
            doador.FatorRh,
            doador.Sexo,
            doador.Peso,
            doador.Telefone,
            doador.Email,
            doador.Endereco,
            doador.Ativo
        });
        // preserve CriadoEm (not set) and let DB/EF handle AtualizadoEm via concurrency token? we'll set explicitly.
        existente.AtualizadoEm = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> InativarAsync(int id)
    {
        var existente = await _db.Doadores.FirstOrDefaultAsync(d => d.Id == id);
        if (existente is null) return false;
        existente.Ativo = false;
        existente.AtualizadoEm = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var existente = await _db.Doadores.FirstOrDefaultAsync(d => d.Id == id);
        if (existente is null) return false;
        _db.Doadores.Remove(existente);
        await _db.SaveChangesAsync();
        return true;
    }

    private static string EscapeLike(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
