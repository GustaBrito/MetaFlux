using Metaflux.Dominio.Enumeracoes;

namespace Metaflux.Dominio.Entidades;

public sealed class Lancamento
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public TipoLancamento Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateOnly Data { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public Guid CategoriaId { get; set; }
    public Guid ContaId { get; set; }
    public bool EhRecorrente { get; set; }
    public Guid? RecorrenciaId { get; set; }
    public bool FoiRealizado { get; set; }
}
