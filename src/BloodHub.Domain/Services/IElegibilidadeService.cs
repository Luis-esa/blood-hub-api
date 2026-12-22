using BloodHub.Domain.Entities;
using BloodHub.Domain.ValueObjects;

namespace BloodHub.Domain.Services;

public interface IElegibilidadeService
{
    ResultadoElegibilidade Verificar(Doador doador, List<Doacao> historicoDoacoes, DateTime dataDoacao, decimal pesoKg);
}
