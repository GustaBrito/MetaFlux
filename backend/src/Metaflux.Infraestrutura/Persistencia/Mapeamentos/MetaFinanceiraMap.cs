using Metaflux.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Metaflux.Infraestrutura.Persistencia.Mapeamentos;

public sealed class MetaFinanceiraMap : IEntityTypeConfiguration<MetaFinanceira>
{
    public void Configure(EntityTypeBuilder<MetaFinanceira> builder)
    {
        builder.ToTable("metas_financeiras");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Titulo).HasMaxLength(120).IsRequired();
        builder.Property(x => x.ValorAlvo).HasColumnType("numeric(18,2)");
        builder.Property(x => x.ValorInicial).HasColumnType("numeric(18,2)");
    }
}
