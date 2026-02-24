namespace Metaflux.Aplicacao.Contratos;

public interface IServicoSenha
{
    string GerarHash(string senha);
    bool Verificar(string hashArmazenado, string senhaInformada);
}
