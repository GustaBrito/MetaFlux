using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.CasosDeUso.Investimentos;

public sealed class RegistrarAporte
{
    private readonly IRepositorioInvestimento _repositorio;

    public RegistrarAporte(IRepositorioInvestimento repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<bool> ExecutarAsync(MovimentacaoInvestimentoEntradaDto entrada, CancellationToken cancellationToken)
    {
        var investimento = await _repositorio.ObterPorIdAsync(entrada.InvestimentoId, cancellationToken);
        if (investimento is null)
        {
            return false;
        }

        await _repositorio.CriarMovimentacaoAsync(new MovimentacaoInvestimento
        {
            Id = Guid.NewGuid(),
            InvestimentoId = entrada.InvestimentoId,
            Tipo = "aporte",
            Valor = entrada.Valor,
            Data = entrada.Data
        }, cancellationToken);

        return true;
    }
}
