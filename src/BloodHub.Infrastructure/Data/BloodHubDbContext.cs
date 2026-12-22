using BloodHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BloodHub.Infrastructure.Data;

public sealed class BloodHubDbContext(DbContextOptions<BloodHubDbContext> options) : DbContext(options)
{
    public DbSet<Doador> Doadores => Set<Doador>();
    public DbSet<Doacao> Doacoes => Set<Doacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BloodHubDbContext).Assembly);
    }
}
