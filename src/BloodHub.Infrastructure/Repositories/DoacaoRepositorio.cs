using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Domain.Entities;
using BloodHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BloodHub.Infrastructure.Repositories;

public sealed class DoacaoRepositorio(BloodHubDbContext db) : IDoacaoRepositorio
{
    private readonly BloodHubDbContext _db = db;

    public async Task<int> InserirAsync(Doacao doacao)
    {
        _db.Doacoes.Add(doacao);
        await DbExceptionTranslator.SaveChangesAsync(_db);
        return doacao.Id;
    }

    public async Task<bool> AtualizarAsync(Doacao doacao)
    {
        var existente = await _db.Doacoes.FirstOrDefaultAsync(d => d.Id == doacao.Id);
        if (existente is null) return false;

        existente.DoadorId = doacao.DoadorId;
        existente.DataDoacao = doacao.DataDoacao.Date;
        existente.PesoKg = doacao.PesoKg;
        existente.VolumeMl = doacao.VolumeMl;
        existente.Status = doacao.Status;
        existente.MotivoRecusa = doacao.MotivoRecusa;
        existente.LocalColeta = doacao.LocalColeta;
        existente.Observacao = doacao.Observacao;

        await DbExceptionTranslator.SaveChangesAsync(_db);
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var existente = await _db.Doacoes.FirstOrDefaultAsync(d => d.Id == id);
        if (existente is null) return false;
        _db.Doacoes.Remove(existente);
        await DbExceptionTranslator.SaveChangesAsync(_db);
        return true;
    }

    public Task<Doacao?> BuscarPorIdAsync(int id)
        => _db.Doacoes.AsNoTracking()
            .Include(d => d.Doador)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<List<Doacao>> ListarComDoadorAsync(int? doadorId = null, DateTime? inicio = null, DateTime? fim = null)
    {
        IQueryable<Doacao> query = _db.Doacoes.AsNoTracking().Include(d => d.Doador);

        if (doadorId.HasValue)
            query = query.Where(d => d.DoadorId == doadorId.Value);
        if (inicio.HasValue)
            query = query.Where(d => d.DataDoacao >= inicio.Value.Date);
        if (fim.HasValue)
            query = query.Where(d => d.DataDoacao <= fim.Value.Date);

        return await query
            .OrderByDescending(d => d.DataDoacao)
            .ThenByDescending(d => d.Id)
            .ToListAsync();
    }

    public async Task<List<Doacao>> ListarPorDoadorAsync(int doadorId)
        => await _db.Doacoes.AsNoTracking()
            .Where(d => d.DoadorId == doadorId)
            .OrderByDescending(d => d.DataDoacao)
            .ThenByDescending(d => d.Id)
            .ToListAsync();

    public async Task<List<Doacao>> ListarRealizadasDoDoadorAsync(int doadorId)
        => await _db.Doacoes.AsNoTracking()
            .Where(d => d.DoadorId == doadorId && d.Status == "Realizada")
            .OrderByDescending(d => d.DataDoacao)
            .ThenByDescending(d => d.Id)
            .ToListAsync();

    public async Task<List<Doacao>> ListarPorPeriodoAsync(DateTime inicio, DateTime fim)
        => await _db.Doacoes.AsNoTracking()
            .Include(d => d.Doador)
            .Where(d => d.DataDoacao >= inicio.Date && d.DataDoacao <= fim.Date)
            .OrderByDescending(d => d.DataDoacao)
            .ThenByDescending(d => d.Id)
            .ToListAsync();
}
