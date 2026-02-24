using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.Contratos;

public interface IRepositorioLancamento
{
    Task CriarAsync(Lancamento lancamento, CancellationToken cancellationToken);
    Task AtualizarAsync(Lancamento lancamento, CancellationToken cancellationToken);
    Task<Lancamento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<LancamentoSaidaDto>> ListarAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken);
    Task RemoverAsync(Guid id, CancellationToken cancellationToken);
    Task<ResumoMensalDto> ObterResumoMensalAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken);
}
