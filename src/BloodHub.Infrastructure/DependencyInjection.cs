using BloodHub.Application.Interfaces.Repositories;
using BloodHub.Infrastructure.Data;
using BloodHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BloodHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = BuildConnectionString(configuration);

        var serverVersion = new MySqlServerVersion(new Version(8, 4, 0));
        services.AddDbContext<BloodHubDbContext>(options =>
            options.UseMySql(connectionString, serverVersion, mySql =>
                mySql.EnableRetryOnFailure()));

        services.AddScoped<IDoadorRepositorio, DoadorRepositorio>();
        services.AddScoped<IDoacaoRepositorio, DoacaoRepositorio>();
        services.AddScoped<IRelatorioRepositorio, RelatorioRepositorio>();

        return services;
    }

    private static string BuildConnectionString(IConfiguration configuration)
    {
        var configured = configuration.GetConnectionString("Default");
        if (!string.IsNullOrWhiteSpace(configured))
            return configured!;

        var host = configuration["MYSQL_HOST"] ?? "localhost";
        var port = configuration["MYSQL_PORT"] ?? "3306";
        var database = configuration["MYSQL_DATABASE"] ?? "bloodhub";
        var user = configuration["MYSQL_USER"] ?? "bloodhub";
        var password = configuration["MYSQL_PASSWORD"] ?? "bloodhub";

        return $"Server={host};Port={port};Database={database};User={user};Password={password};";
    }
}
