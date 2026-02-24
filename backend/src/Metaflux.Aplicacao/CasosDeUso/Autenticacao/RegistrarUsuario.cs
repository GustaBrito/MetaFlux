using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.CasosDeUso.Autenticacao;

public sealed class RegistrarUsuario
{
    private readonly IRepositorioUsuario _repositorioUsuario;
    private readonly IServicoSenha _servicoSenha;

    public RegistrarUsuario(IRepositorioUsuario repositorioUsuario, IServicoSenha servicoSenha)
    {
        _repositorioUsuario = repositorioUsuario;
        _servicoSenha = servicoSenha;
    }

    public async Task<Guid?> ExecutarAsync(RegistrarUsuarioEntradaDto entrada, CancellationToken cancellationToken)
    {
        var email = entrada.Email.Trim().ToLowerInvariant();
        var existente = await _repositorioUsuario.ObterPorEmailAsync(email, cancellationToken);
        if (existente is not null)
        {
            return null;
        }

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = entrada.Nome.Trim(),
            Email = email,
            SenhaHash = _servicoSenha.GerarHash(entrada.Senha),
            Moeda = "BRL",
            DiaFechamentoMes = 1
        };

        await _repositorioUsuario.CriarAsync(usuario, cancellationToken);
        return usuario.Id;
    }
}
