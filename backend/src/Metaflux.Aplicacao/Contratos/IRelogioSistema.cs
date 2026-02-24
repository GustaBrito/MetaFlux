namespace Metaflux.Aplicacao.Contratos;

public interface IRelogioSistema
{
    DateOnly Hoje();
    DateTime AgoraUtc();
}
