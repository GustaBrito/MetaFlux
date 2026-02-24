using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.Contratos;

public interface IRepositorioMeta
{
    Task CriarAsync(MetaFinanceira meta, CancellationToken cancellationToken);
    Task<MetaFinanceira?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<MetaFinanceira>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken);
    Task<decimal> SomarAportesDaMetaAsync(Guid metaId, CancellationToken cancellationToken);
}
