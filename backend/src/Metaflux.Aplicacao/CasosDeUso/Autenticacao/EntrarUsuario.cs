using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.CasosDeUso.Autenticacao;

public sealed class EntrarUsuario
{
    private readonly IRepositorioUsuario _repositorioUsuario;
    private readonly IServicoSenha _servicoSenha;
    private readonly IRelogioSistema _relogio;

    public EntrarUsuario(IRepositorioUsuario repositorioUsuario, IServicoSenha servicoSenha, IRelogioSistema relogio)
    {
        _repositorioUsuario = repositorioUsuario;
        _servicoSenha = servicoSenha;
        _relogio = relogio;
    }

    public async Task<Usuario?> ExecutarAsync(EntrarEntradaDto entrada, CancellationToken cancellationToken)
    {
        var email = entrada.Email.Trim().ToLowerInvariant();
        var usuario = await _repositorioUsuario.ObterPorEmailAsync(email, cancellationToken);

        if (usuario is null)
        {
            return null;
        }

        return _servicoSenha.Verificar(usuario.SenhaHash, entrada.Senha) ? usuario : null;
    }

    public RefreshTokenUsuario CriarRefreshToken(Guid usuarioId, string token)
    {
        return new RefreshTokenUsuario
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Token = token,
            CriadoEmUtc = _relogio.AgoraUtc(),
            ExpiraEmUtc = _relogio.AgoraUtc().AddDays(7)
        };
    }
}
