using Metaflux.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Metaflux.Infraestrutura.Persistencia.Mapeamentos;

public sealed class RefreshTokenUsuarioMap : IEntityTypeConfiguration<RefreshTokenUsuario>
{
    public void Configure(EntityTypeBuilder<RefreshTokenUsuario> builder)
    {
        builder.ToTable("refresh_tokens_usuarios");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Token).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.Token).IsUnique();
        builder.Property(x => x.CriadoEmUtc).IsRequired();
        builder.Property(x => x.ExpiraEmUtc).IsRequired();
    }
}
