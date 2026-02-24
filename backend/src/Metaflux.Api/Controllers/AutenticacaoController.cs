using Metaflux.Aplicacao.CasosDeUso.Autenticacao;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Infraestrutura.Seguranca;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.Api.Controllers;

[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController : ControllerBase
{
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(
        [FromServices] RegistrarUsuario casoDeUso,
        [FromBody] RegistrarUsuarioEntradaDto request,
        CancellationToken cancellationToken)
    {
        var usuarioId = await casoDeUso.ExecutarAsync(request, cancellationToken);

        if (usuarioId is null)
        {
            return Conflict(new { mensagem = "Email ja cadastrado." });
        }

        return Ok(new { mensagem = "Usuario registrado.", usuarioId });
    }

    [HttpPost("entrar")]
    public async Task<IActionResult> Entrar(
        [FromServices] EntrarUsuario casoDeUso,
        [FromServices] IRepositorioUsuario repositorioUsuario,
        [FromServices] IServicoTokenJwt servicoTokenJwt,
        [FromServices] IRelogioSistema relogio,
        [FromBody] EntrarEntradaDto request,
        CancellationToken cancellationToken)
    {
        var usuario = await casoDeUso.ExecutarAsync(request, cancellationToken);
        if (usuario is null)
        {
            return Unauthorized(new { mensagem = "Credenciais invalidas." });
        }

        var accessToken = servicoTokenJwt.GerarAcesso(usuario.Id.ToString(), usuario.Email);
        var refreshToken = servicoTokenJwt.GerarRefreshToken();

        var refreshEntidade = casoDeUso.CriarRefreshToken(usuario.Id, refreshToken);
        await repositorioUsuario.CriarRefreshTokenAsync(refreshEntidade, cancellationToken);

        return Ok(new AutenticacaoSaidaDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiraEmUtc = relogio.AgoraUtc().AddMinutes(120)
        });
    }

    [HttpPost("atualizar-token")]
    public async Task<IActionResult> AtualizarToken(
        [FromServices] AtualizarTokenUsuario casoDeUso,
        [FromServices] EntrarUsuario entrarUsuario,
        [FromServices] IRepositorioUsuario repositorioUsuario,
        [FromServices] IServicoTokenJwt servicoTokenJwt,
        [FromServices] IRelogioSistema relogio,
        [FromBody] AtualizarTokenEntradaDto request,
        CancellationToken cancellationToken)
    {
        var resultado = await casoDeUso.ExecutarAsync(request.RefreshToken, cancellationToken);
        if (resultado is null)
        {
            return Unauthorized(new { mensagem = "Refresh token invalido ou expirado." });
        }

        var accessToken = servicoTokenJwt.GerarAcesso(resultado.Value.Usuario.Id.ToString(), resultado.Value.Usuario.Email);
        var novoRefresh = servicoTokenJwt.GerarRefreshToken();
        var refreshEntidade = entrarUsuario.CriarRefreshToken(resultado.Value.Usuario.Id, novoRefresh);
        await repositorioUsuario.CriarRefreshTokenAsync(refreshEntidade, cancellationToken);

        return Ok(new AutenticacaoSaidaDto
        {
            AccessToken = accessToken,
            RefreshToken = novoRefresh,
            ExpiraEmUtc = relogio.AgoraUtc().AddMinutes(120)
        });
    }
}

