using Metaflux.Aplicacao.Contratos;
using Metaflux.Dominio.Entidades;
using Metaflux.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Metaflux.Infraestrutura.Repositorios;

public sealed class RepositorioUsuario : IRepositorioUsuario
{
    private readonly MetafluxDbContext _contexto;

    public RepositorioUsuario(MetafluxDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _contexto.Usuarios.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _contexto.Usuarios.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task CriarAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        await _contexto.Usuarios.AddAsync(usuario, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task CriarRefreshTokenAsync(RefreshTokenUsuario refreshToken, CancellationToken cancellationToken)
    {
        await _contexto.RefreshTokensUsuarios.AddAsync(refreshToken, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public Task<RefreshTokenUsuario?> ObterRefreshTokenAsync(string token, CancellationToken cancellationToken)
    {
        return _contexto.RefreshTokensUsuarios.FirstOrDefaultAsync(x => x.Token == token, cancellationToken);
    }

    public async Task AtualizarRefreshTokenAsync(RefreshTokenUsuario refreshToken, CancellationToken cancellationToken)
    {
        _contexto.RefreshTokensUsuarios.Update(refreshToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
