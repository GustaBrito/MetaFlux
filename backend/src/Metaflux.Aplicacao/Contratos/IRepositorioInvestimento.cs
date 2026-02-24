using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.Contratos;

public interface IRepositorioInvestimento
{
    Task CriarAsync(Investimento investimento, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Investimento>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken);
    Task<Investimento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task CriarMovimentacaoAsync(MovimentacaoInvestimento movimentacao, CancellationToken cancellationToken);
}
