using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;

namespace Metaflux.Aplicacao.CasosDeUso.Lancamentos;

public sealed class AtualizarLancamento
{
    private readonly IRepositorioLancamento _repositorio;

    public AtualizarLancamento(IRepositorioLancamento repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<bool> ExecutarAsync(Guid id, LancamentoEntradaDto entrada, CancellationToken cancellationToken)
    {
        var atual = await _repositorio.ObterPorIdAsync(id, cancellationToken);
        if (atual is null)
        {
            return false;
        }

        atual.Tipo = entrada.Tipo;
        atual.Valor = entrada.Valor;
        atual.Data = entrada.Data;
        atual.Descricao = entrada.Descricao;
        atual.CategoriaId = entrada.CategoriaId;
        atual.ContaId = entrada.ContaId;
        atual.EhRecorrente = entrada.EhRecorrente;
        atual.RecorrenciaId = entrada.RecorrenciaId;

        await _repositorio.AtualizarAsync(atual, cancellationToken);
        return true;
    }
}
