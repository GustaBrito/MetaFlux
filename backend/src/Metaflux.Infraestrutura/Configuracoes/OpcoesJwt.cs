namespace Metaflux.Infraestrutura.Configuracoes;

public sealed class OpcoesJwt
{
    public const string Secao = "Jwt";

    public string Emissor { get; set; } = string.Empty;
    public string Publico { get; set; } = string.Empty;
    public string Chave { get; set; } = string.Empty;
    public int ExpiracaoMinutos { get; set; } = 60;
}
