using BloodHub.Domain.Entities;

namespace BloodHub.Application.Interfaces.Repositories;

public interface IDoacaoRepositorio
{
    Task<int> InserirAsync(Doacao doacao);
    Task<bool> AtualizarAsync(Doacao doacao);
    Task<bool> ExcluirAsync(int id);
    Task<Doacao?> BuscarPorIdAsync(int id);
    Task<List<Doacao>> ListarComDoadorAsync(int? doadorId = null, DateTime? inicio = null, DateTime? fim = null);
    Task<List<Doacao>> ListarPorDoadorAsync(int doadorId);
    Task<List<Doacao>> ListarRealizadasDoDoadorAsync(int doadorId);
    Task<List<Doacao>> ListarPorPeriodoAsync(DateTime inicio, DateTime fim);
}
