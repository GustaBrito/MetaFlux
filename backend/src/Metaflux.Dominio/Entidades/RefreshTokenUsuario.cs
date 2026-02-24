namespace Metaflux.Dominio.Entidades;

public sealed class RefreshTokenUsuario
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime CriadoEmUtc { get; set; }
    public DateTime ExpiraEmUtc { get; set; }
    public DateTime? RevogadoEmUtc { get; set; }

    public bool Ativo => RevogadoEmUtc is null && ExpiraEmUtc > DateTime.UtcNow;
}
