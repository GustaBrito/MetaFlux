using Metaflux.Aplicacao.CasosDeUso.Lancamentos;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/lancamentos")]
public sealed class LancamentosController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] ListarLancamentos casoDeUso,
        [FromQuery] Guid usuarioId,
        [FromQuery] string? mes,
        [FromQuery] int? ano,
        [FromQuery(Name = "mesNumero")] int? mesNumero,
        CancellationToken cancellationToken)
    {
        if (!TryObterPeriodo(mes, ano, mesNumero, out var anoValor, out var mesValor))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "ParametrosInvalidos",
                Detail = "Informe mes=YYYY-MM ou os campos ano e mesNumero.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var itens = await casoDeUso.ExecutarAsync(usuarioId, anoValor, mesValor, cancellationToken);
        return Ok(itens);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromServices] CriarLancamento casoDeUso,
        [FromBody] LancamentoEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var id = await casoDeUso.ExecutarAsync(entrada, cancellationToken);
        return Created($"/api/lancamentos/{id}", new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromServices] AtualizarLancamento casoDeUso,
        [FromBody] LancamentoEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var ok = await casoDeUso.ExecutarAsync(id, entrada, cancellationToken);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(
        Guid id,
        [FromServices] IRepositorioLancamento repositorio,
        CancellationToken cancellationToken)
    {
        await repositorio.RemoverAsync(id, cancellationToken);
        return NoContent();
    }

    private static bool TryObterPeriodo(string? mes, int? ano, int? mesNumero, out int anoValor, out int mesValor)
    {
        anoValor = 0;
        mesValor = 0;

        if (!string.IsNullOrWhiteSpace(mes))
        {
            var partes = mes.Split('-');
            if (partes.Length == 2 && int.TryParse(partes[0], out anoValor) && int.TryParse(partes[1], out mesValor))
            {
                return mesValor is >= 1 and <= 12;
            }

            return false;
        }

        if (ano.HasValue && mesNumero.HasValue && mesNumero.Value is >= 1 and <= 12)
        {
            anoValor = ano.Value;
            mesValor = mesNumero.Value;
            return true;
        }

        return false;
    }
}
