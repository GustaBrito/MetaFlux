using Metaflux.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Metaflux.Infraestrutura.Persistencia.Mapeamentos;

public sealed class UsuarioMap : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(160).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.SenhaHash).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Moeda).HasMaxLength(3).IsRequired();
    }
}
