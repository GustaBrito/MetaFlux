namespace Metaflux.Dominio.Entidades;

public sealed class Usuario
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Moeda { get; set; } = "BRL";
    public int DiaFechamentoMes { get; set; } = 1;
}
