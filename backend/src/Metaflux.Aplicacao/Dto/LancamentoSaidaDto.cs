using Metaflux.Dominio.Enumeracoes;

namespace Metaflux.Aplicacao.Dto;

public sealed class LancamentoSaidaDto
{
    public Guid Id { get; set; }
    public TipoLancamento Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateOnly Data { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Conta { get; set; } = string.Empty;
}
