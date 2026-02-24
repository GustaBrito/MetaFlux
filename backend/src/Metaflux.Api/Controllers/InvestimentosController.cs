using Metaflux.Aplicacao.CasosDeUso.Investimentos;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/investimentos")]
public sealed class InvestimentosController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] IRepositorioInvestimento repositorio,
        [FromQuery] Guid usuarioId,
        CancellationToken cancellationToken)
    {
        var investimentos = await repositorio.ListarAsync(usuarioId, cancellationToken);
        return Ok(investimentos);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] InvestimentoEntradaDto entrada,
        [FromServices] IRepositorioInvestimento repositorio,
        CancellationToken cancellationToken)
    {
        var investimento = new Investimento
        {
            Id = Guid.NewGuid(),
            UsuarioId = entrada.UsuarioId,
            Nome = entrada.Nome,
            RendimentoPercentualMensal = entrada.RendimentoPercentualMensal
        };

        await repositorio.CriarAsync(investimento, cancellationToken);
        return Created($"/api/investimentos/{investimento.Id}", investimento);
    }

    [HttpPost("{id:guid}/aporte")]
    public async Task<IActionResult> Aporte(
        Guid id,
        [FromBody] MovimentacaoInvestimentoEntradaDto entrada,
        [FromServices] RegistrarAporte casoDeUso,
        CancellationToken cancellationToken)
    {
        entrada.InvestimentoId = id;
        var ok = await casoDeUso.ExecutarAsync(entrada, cancellationToken);
        return ok ? Ok() : NotFound();
    }

    [HttpPost("{id:guid}/resgate")]
    public async Task<IActionResult> Resgate(
        Guid id,
        [FromBody] MovimentacaoInvestimentoEntradaDto entrada,
        [FromServices] RegistrarResgate casoDeUso,
        CancellationToken cancellationToken)
    {
        entrada.InvestimentoId = id;
        var ok = await casoDeUso.ExecutarAsync(entrada, cancellationToken);
        return ok ? Ok() : NotFound();
    }
}
