namespace Metaflux.Aplicacao.Dto;

public sealed class RegistrarUsuarioEntradaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
