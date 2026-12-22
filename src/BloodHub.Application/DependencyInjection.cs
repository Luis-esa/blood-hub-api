using BloodHub.Application.Interfaces.Services;
using BloodHub.Application.Services;
using BloodHub.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BloodHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IElegibilidadeService, ElegibilidadeService>();
        services.AddScoped<IDoadorService, DoadorService>();
        services.AddScoped<IDoacaoService, DoacaoService>();
        services.AddScoped<IRelatorioService, RelatorioService>();
        return services;
    }
}
