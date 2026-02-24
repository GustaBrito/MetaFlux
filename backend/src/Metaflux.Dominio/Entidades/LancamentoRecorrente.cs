using Metaflux.Dominio.Enumeracoes;

namespace Metaflux.Dominio.Entidades;

public sealed class LancamentoRecorrente
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public TipoLancamento Tipo { get; set; }
    public decimal ValorBase { get; set; }
    public Periodicidade Periodicidade { get; set; }
    public int DiaVencimento { get; set; }
    public bool Ativo { get; set; } = true;
}
