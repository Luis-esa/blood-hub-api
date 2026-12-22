using BloodHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodHub.Infrastructure.Data.Configurations;

public sealed class DoacaoConfiguration : IEntityTypeConfiguration<Doacao>
{
    public void Configure(EntityTypeBuilder<Doacao> builder)
    {
        builder.ToTable("doacoes");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.DoadorId).HasColumnName("doador_id").IsRequired();
        builder.Property(x => x.DataDoacao).HasColumnName("data_doacao").HasColumnType("date").IsRequired();
        builder.Property(x => x.PesoKg).HasColumnName("peso_kg").HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.VolumeMl).HasColumnName("volume_ml").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Realizada").IsRequired();
        builder.Property(x => x.MotivoRecusa).HasColumnName("motivo_recusa").HasMaxLength(255);
        builder.Property(x => x.LocalColeta).HasColumnName("local_coleta").HasMaxLength(120).HasDefaultValue("Hemocentro Central").IsRequired();
        builder.Property(x => x.Observacao).HasColumnName("observacao").HasMaxLength(255);
        builder.Property(x => x.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();

        builder.HasIndex(x => x.DoadorId).HasDatabaseName("idx_doacoes_doador_id");
        builder.HasIndex(x => x.DataDoacao).HasDatabaseName("idx_doacoes_data_doacao");
    }
}
