namespace Metaflux.Aplicacao.Dto;

public sealed class MetaFinanceiraEntradaDto
{
    public Guid UsuarioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public decimal ValorAlvo { get; set; }
    public DateOnly DataAlvo { get; set; }
    public decimal ValorInicial { get; set; }
}
