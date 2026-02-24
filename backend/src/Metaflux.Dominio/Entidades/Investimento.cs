namespace Metaflux.Dominio.Entidades;

public sealed class Investimento
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal RendimentoPercentualMensal { get; set; }
}
