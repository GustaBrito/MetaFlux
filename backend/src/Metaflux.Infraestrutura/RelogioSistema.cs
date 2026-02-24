using Metaflux.Aplicacao.Contratos;

namespace Metaflux.Infraestrutura;

public sealed class RelogioSistema : IRelogioSistema
{
    public DateOnly Hoje() => DateOnly.FromDateTime(DateTime.Today);

    public DateTime AgoraUtc() => DateTime.UtcNow;
}
