using Metaflux.Aplicacao.CasosDeUso.ResumoMensal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/resumo-mensal")]
public sealed class ResumoMensalController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Obter(
        [FromServices] ObterResumoMensal casoDeUso,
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

        var resumo = await casoDeUso.ExecutarAsync(usuarioId, anoValor, mesValor, cancellationToken);
        return Ok(resumo);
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
