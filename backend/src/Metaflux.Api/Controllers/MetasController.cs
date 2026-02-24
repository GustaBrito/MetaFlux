using Metaflux.Aplicacao.CasosDeUso.Metas;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;
using Metaflux.Dominio.Enumeracoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/metas")]
public sealed class MetasController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] IRepositorioMeta repositorio,
        [FromQuery] Guid usuarioId,
        CancellationToken cancellationToken)
    {
        var metas = await repositorio.ListarAsync(usuarioId, cancellationToken);
        return Ok(metas);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromServices] CriarMeta casoDeUso,
        [FromBody] MetaFinanceiraEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var id = await casoDeUso.ExecutarAsync(entrada, cancellationToken);
        return Created($"/api/metas/{id}", new { id });
    }

    [HttpGet("{id:guid}/progresso")]
    public async Task<IActionResult> Progresso(
        Guid id,
        [FromServices] ObterProgressoMeta casoDeUso,
        CancellationToken cancellationToken)
    {
        var progresso = await casoDeUso.ExecutarAsync(id, cancellationToken);
        return progresso is null ? NotFound() : Ok(progresso);
    }

    [HttpPost("{id:guid}/aporte")]
    public async Task<IActionResult> Aporte(
        Guid id,
        [FromBody] AporteMetaEntradaDto entrada,
        [FromServices] IRepositorioMeta repositorioMeta,
        [FromServices] IRepositorioLancamento repositorioLancamento,
        CancellationToken cancellationToken)
    {
        var meta = await repositorioMeta.ObterPorIdAsync(id, cancellationToken);
        if (meta is null)
        {
            return NotFound();
        }

        var lancamento = new Lancamento
        {
            Id = Guid.NewGuid(),
            UsuarioId = entrada.UsuarioId,
            Tipo = TipoLancamento.Despesa,
            Valor = entrada.Valor,
            Data = entrada.Data,
            Descricao = string.IsNullOrWhiteSpace(entrada.Descricao) ? $"Aporte meta: {meta.Titulo}" : entrada.Descricao,
            CategoriaId = entrada.CategoriaId,
            ContaId = entrada.ContaId,
            EhRecorrente = false,
            RecorrenciaId = meta.Id,
            FoiRealizado = true
        };

        await repositorioLancamento.CriarAsync(lancamento, cancellationToken);
        return Created($"/api/lancamentos/{lancamento.Id}", new { id = lancamento.Id });
    }
}
