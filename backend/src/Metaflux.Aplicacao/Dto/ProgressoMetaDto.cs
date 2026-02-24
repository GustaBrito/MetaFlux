namespace Metaflux.Aplicacao.Dto;

public sealed class ProgressoMetaDto
{
    public Guid MetaId { get; set; }
    public decimal ValorAlvo { get; set; }
    public decimal ValorAtual { get; set; }
    public decimal ValorFaltante { get; set; }
    public decimal ValorMensalSugerido { get; set; }
    public string Status { get; set; } = string.Empty;
}
