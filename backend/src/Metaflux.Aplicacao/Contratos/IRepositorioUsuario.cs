using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.Contratos;

public interface IRepositorioUsuario
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken);
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task CriarAsync(Usuario usuario, CancellationToken cancellationToken);

    Task CriarRefreshTokenAsync(RefreshTokenUsuario refreshToken, CancellationToken cancellationToken);
    Task<RefreshTokenUsuario?> ObterRefreshTokenAsync(string token, CancellationToken cancellationToken);
    Task AtualizarRefreshTokenAsync(RefreshTokenUsuario refreshToken, CancellationToken cancellationToken);
}
