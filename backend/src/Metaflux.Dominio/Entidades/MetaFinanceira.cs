using Metaflux.Dominio.Enumeracoes;

namespace Metaflux.Dominio.Entidades;

public sealed class MetaFinanceira
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public decimal ValorAlvo { get; set; }
    public DateOnly DataAlvo { get; set; }
    public decimal ValorInicial { get; set; }
    public StatusMeta Status { get; set; } = StatusMeta.EmAndamento;

    public decimal CalcularProgresso(decimal totalAportes) => ValorInicial + totalAportes;
}
