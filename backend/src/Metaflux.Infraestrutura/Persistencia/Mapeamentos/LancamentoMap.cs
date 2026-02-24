using Metaflux.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Metaflux.Infraestrutura.Persistencia.Mapeamentos;

public sealed class LancamentoMap : IEntityTypeConfiguration<Lancamento>
{
    public void Configure(EntityTypeBuilder<Lancamento> builder)
    {
        builder.ToTable("lancamentos");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Descricao).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Valor).HasColumnType("numeric(18,2)");
    }
}
