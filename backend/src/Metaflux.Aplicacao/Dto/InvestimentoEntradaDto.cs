namespace Metaflux.Aplicacao.Dto;

public sealed class InvestimentoEntradaDto
{
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal RendimentoPercentualMensal { get; set; }
}
