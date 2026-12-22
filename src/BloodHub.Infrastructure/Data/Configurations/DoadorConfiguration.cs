using BloodHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodHub.Infrastructure.Data.Configurations;

public sealed class DoadorConfiguration : IEntityTypeConfiguration<Doador>
{
    public void Configure(EntityTypeBuilder<Doador> builder)
    {
        builder.ToTable("doadores");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Cpf).HasColumnName("cpf").HasMaxLength(11).IsFixedLength().IsRequired();
        builder.HasIndex(x => x.Cpf).IsUnique().HasDatabaseName("uq_doadores_cpf");
        builder.HasIndex(x => x.Nome).HasDatabaseName("ix_doadores_nome");
        builder.Property(x => x.DataNascimento).HasColumnName("data_nascimento").HasColumnType("date").IsRequired();
        builder.Property(x => x.TipoSanguineo).HasColumnName("tipo_sanguineo").HasMaxLength(3).IsRequired();
        builder.Property(x => x.FatorRh).HasColumnName("fator_rh").HasMaxLength(1).IsFixedLength().IsRequired();
        builder.Property(x => x.Sexo).HasColumnName("sexo").HasMaxLength(1).IsFixedLength().IsRequired();
        builder.Property(x => x.Peso).HasColumnName("peso").HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.Telefone).HasColumnName("telefone").HasMaxLength(20);
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
        builder.Property(x => x.Endereco).HasColumnName("endereco").HasMaxLength(255);
        builder.Property(x => x.Ativo).HasColumnName("ativo").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
        builder.Property(x => x.AtualizadoEm).HasColumnName("atualizado_em").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAddOrUpdate();

        builder.HasMany(x => x.Doacoes)
            .WithOne(x => x.Doador)
            .HasForeignKey(x => x.DoadorId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_doacoes_doador");
    }
}
