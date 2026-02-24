using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;

namespace Metaflux.Aplicacao.CasosDeUso.ResumoMensal;

public sealed class ObterResumoMensal
{
    private readonly IRepositorioLancamento _repositorioLancamento;

    public ObterResumoMensal(IRepositorioLancamento repositorioLancamento)
    {
        _repositorioLancamento = repositorioLancamento;
    }

    public Task<ResumoMensalDto> ExecutarAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken)
    {
        return _repositorioLancamento.ObterResumoMensalAsync(usuarioId, ano, mes, cancellationToken);
    }
}
