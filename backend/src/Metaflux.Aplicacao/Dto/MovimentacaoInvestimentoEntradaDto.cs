namespace Metaflux.Aplicacao.Dto;

public sealed class MovimentacaoInvestimentoEntradaDto
{
    public Guid InvestimentoId { get; set; }
    public decimal Valor { get; set; }
    public DateOnly Data { get; set; }
}
