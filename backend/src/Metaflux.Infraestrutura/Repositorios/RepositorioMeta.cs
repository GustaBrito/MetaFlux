using Metaflux.Aplicacao.Contratos;
using Metaflux.Dominio.Entidades;
using Metaflux.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Metaflux.Infraestrutura.Repositorios;

public sealed class RepositorioMeta : IRepositorioMeta
{
    private readonly MetafluxDbContext _contexto;

    public RepositorioMeta(MetafluxDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task CriarAsync(MetaFinanceira meta, CancellationToken cancellationToken)
    {
        await _contexto.MetasFinanceiras.AddAsync(meta, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public Task<MetaFinanceira?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _contexto.MetasFinanceiras.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<MetaFinanceira>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        return await _contexto.MetasFinanceiras
            .AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId)
            .OrderBy(x => x.DataAlvo)
            .ToListAsync(cancellationToken);
    }

    public Task<decimal> SomarAportesDaMetaAsync(Guid metaId, CancellationToken cancellationToken)
    {
        return _contexto.Lancamentos
            .AsNoTracking()
            .Where(x => x.RecorrenciaId == metaId)
            .SumAsync(x => x.Valor, cancellationToken);
    }
}
