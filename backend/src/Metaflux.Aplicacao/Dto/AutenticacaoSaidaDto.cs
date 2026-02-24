namespace Metaflux.Aplicacao.Dto;

public sealed class AutenticacaoSaidaDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiraEmUtc { get; set; }
}
