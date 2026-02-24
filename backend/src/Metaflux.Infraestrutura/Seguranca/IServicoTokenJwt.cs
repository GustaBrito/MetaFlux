namespace Metaflux.Infraestrutura.Seguranca;

public interface IServicoTokenJwt
{
    string GerarAcesso(string usuarioId, string email);
    string GerarRefreshToken();
}
