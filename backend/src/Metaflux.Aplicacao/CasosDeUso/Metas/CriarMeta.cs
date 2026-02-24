using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;

namespace Metaflux.Aplicacao.CasosDeUso.Metas;

public sealed class CriarMeta
{
    private readonly IRepositorioMeta _repositorioMeta;

    public CriarMeta(IRepositorioMeta repositorioMeta)
    {
        _repositorioMeta = repositorioMeta;
    }

    public async Task<Guid> ExecutarAsync(MetaFinanceiraEntradaDto entrada, CancellationToken cancellationToken)
    {
        var meta = new MetaFinanceira
        {
            Id = Guid.NewGuid(),
            UsuarioId = entrada.UsuarioId,
            Titulo = entrada.Titulo,
            ValorAlvo = entrada.ValorAlvo,
            DataAlvo = entrada.DataAlvo,
            ValorInicial = entrada.ValorInicial
        };

        await _repositorioMeta.CriarAsync(meta, cancellationToken);
        return meta.Id;
    }
}
