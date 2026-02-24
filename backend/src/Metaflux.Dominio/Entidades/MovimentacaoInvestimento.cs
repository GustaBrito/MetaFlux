namespace Metaflux.Dominio.Entidades;

public sealed class MovimentacaoInvestimento
{
    public Guid Id { get; set; }
    public Guid InvestimentoId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateOnly Data { get; set; }
}
