using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;

namespace Metaflux.Aplicacao.CasosDeUso.Lancamentos;

public sealed class CriarLancamento
{
    private readonly IRepositorioLancamento _repositorio;

    public CriarLancamento(IRepositorioLancamento repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<Guid> ExecutarAsync(LancamentoEntradaDto entrada, CancellationToken cancellationToken)
    {
        var entidade = entrada.ParaEntidade();
        await _repositorio.CriarAsync(entidade, cancellationToken);
        return entidade.Id;
    }
}
