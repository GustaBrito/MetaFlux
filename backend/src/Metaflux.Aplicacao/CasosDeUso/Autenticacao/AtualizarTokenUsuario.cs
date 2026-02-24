using Metaflux.Aplicacao.Contratos;
using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.CasosDeUso.Autenticacao;

public sealed class AtualizarTokenUsuario
{
    private readonly IRepositorioUsuario _repositorioUsuario;
    private readonly IRelogioSistema _relogio;

    public AtualizarTokenUsuario(IRepositorioUsuario repositorioUsuario, IRelogioSistema relogio)
    {
        _repositorioUsuario = repositorioUsuario;
        _relogio = relogio;
    }

    public async Task<(Usuario Usuario, RefreshTokenUsuario TokenAtual)?> ExecutarAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var atual = await _repositorioUsuario.ObterRefreshTokenAsync(refreshToken, cancellationToken);
        if (atual is null || !atual.Ativo)
        {
            return null;
        }

        atual.RevogadoEmUtc = _relogio.AgoraUtc();
        await _repositorioUsuario.AtualizarRefreshTokenAsync(atual, cancellationToken);

        var usuario = await _repositorioUsuario.ObterPorIdAsync(atual.UsuarioId, cancellationToken);
        if (usuario is null)
        {
            return null;
        }

        return (usuario, atual);
    }
}
