using BloodHub.Application.DTOs.Doadores;

namespace BloodHub.Application.Interfaces.Services;

public interface IDoadorService
{
    Task<DoadorResponse> CadastrarAsync(DoadorRequest request);
    Task<List<DoadorResponse>> ListarAsync(bool? ativo = null, string? cpf = null, string? nome = null);
    Task<DoadorResponse> BuscarPorIdAsync(int id);
    Task<DoadorResponse> AtualizarAsync(int id, DoadorRequest request);
    Task InativarAsync(int id);
    Task ExcluirAsync(int id);
}
