namespace Metaflux.Aplicacao.Dto;

public sealed class ResumoMensalDto
{
    public decimal SaldoAtual { get; set; }
    public decimal ReceitasPrevistas { get; set; }
    public decimal DespesasFixasPrevistas { get; set; }
    public decimal DespesasVariaveisPrevistas { get; set; }
    public decimal AportesPlanejados { get; set; }
    public decimal ResgatesPlanejados { get; set; }
    public decimal SaldoEstimado { get; set; }
    public List<string> TopCategorias { get; set; } = new();
}
