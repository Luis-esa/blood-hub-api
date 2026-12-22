using BloodHub.Application.DTOs.Doacoes;
using BloodHub.Application.DTOs.Doadores;

namespace BloodHub.Application.Interfaces.Services;

public interface IDoacaoService
{
    Task<DoacaoResponse> RegistrarAsync(DoacaoRequest request);
    Task<List<DoacaoResponse>> ListarAsync(int? doadorId = null, DateTime? inicio = null, DateTime? fim = null);
    Task<DoacaoResponse> BuscarPorIdAsync(int id);
    Task<DoacaoResponse> AtualizarAsync(int id, DoacaoRequest request);
    Task ExcluirAsync(int id);
    Task<List<DoadorResponse>> ListarDoadoresAptosHojeAsync();
    Task<ResultadoElegibilidadeResponse> AvaliarElegibilidadeAsync(AvaliarElegibilidadeRequest request);
}
