using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;

namespace Metaflux.Aplicacao.CasosDeUso.Lancamentos;

public sealed class ListarLancamentos
{
    private readonly IRepositorioLancamento _repositorio;

    public ListarLancamentos(IRepositorioLancamento repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<IReadOnlyCollection<LancamentoSaidaDto>> ExecutarAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken)
    {
        return _repositorio.ListarAsync(usuarioId, ano, mes, cancellationToken);
    }
}
