using Metaflux.Aplicacao.Contratos;
using Metaflux.Dominio.Entidades;
using Metaflux.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Metaflux.Infraestrutura.Repositorios;

public sealed class RepositorioInvestimento : IRepositorioInvestimento
{
    private readonly MetafluxDbContext _contexto;

    public RepositorioInvestimento(MetafluxDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task CriarAsync(Investimento investimento, CancellationToken cancellationToken)
    {
        await _contexto.Investimentos.AddAsync(investimento, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Investimento>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        return await _contexto.Investimentos
            .AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId)
            .ToListAsync(cancellationToken);
    }

    public Task<Investimento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _contexto.Investimentos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task CriarMovimentacaoAsync(MovimentacaoInvestimento movimentacao, CancellationToken cancellationToken)
    {
        await _contexto.MovimentacoesInvestimento.AddAsync(movimentacao, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
