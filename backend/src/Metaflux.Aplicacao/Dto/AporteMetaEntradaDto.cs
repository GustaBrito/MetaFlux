namespace Metaflux.Aplicacao.Dto;

public sealed class AporteMetaEntradaDto
{
    public Guid UsuarioId { get; set; }
    public decimal Valor { get; set; }
    public DateOnly Data { get; set; }
    public Guid CategoriaId { get; set; }
    public Guid ContaId { get; set; }
    public string? Descricao { get; set; }
}
