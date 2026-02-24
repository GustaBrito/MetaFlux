using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;
using Metaflux.Dominio.Enumeracoes;
using Metaflux.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Metaflux.Infraestrutura.Repositorios;

public sealed class RepositorioLancamento : IRepositorioLancamento
{
    private readonly MetafluxDbContext _contexto;

    public RepositorioLancamento(MetafluxDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task CriarAsync(Lancamento lancamento, CancellationToken cancellationToken)
    {
        await _contexto.Lancamentos.AddAsync(lancamento, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Lancamento lancamento, CancellationToken cancellationToken)
    {
        _contexto.Lancamentos.Update(lancamento);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public Task<Lancamento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _contexto.Lancamentos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<LancamentoSaidaDto>> ListarAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken)
    {
        var inicio = new DateOnly(ano, mes, 1);
        var fim = new DateOnly(ano, mes, DateTime.DaysInMonth(ano, mes));

        return await _contexto.Lancamentos
            .AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId && x.Data >= inicio && x.Data <= fim)
            .OrderByDescending(x => x.Data)
            .Select(x => new LancamentoSaidaDto
            {
                Id = x.Id,
                Tipo = x.Tipo,
                Valor = x.Valor,
                Data = x.Data,
                Descricao = x.Descricao,
                Categoria = "Categoria",
                Conta = "Conta"
            })
            .ToListAsync(cancellationToken);
    }

    public async Task RemoverAsync(Guid id, CancellationToken cancellationToken)
    {
        var entidade = await _contexto.Lancamentos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entidade is null)
        {
            return;
        }

        _contexto.Lancamentos.Remove(entidade);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task<ResumoMensalDto> ObterResumoMensalAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken)
    {
        var inicio = new DateOnly(ano, mes, 1);
        var fim = new DateOnly(ano, mes, DateTime.DaysInMonth(ano, mes));

        var lancamentos = await _contexto.Lancamentos
            .AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId && x.Data >= inicio && x.Data <= fim)
            .ToListAsync(cancellationToken);

        var receitas = lancamentos.Where(x => x.Tipo == TipoLancamento.Receita).Sum(x => x.Valor);
        var despesasFixas = lancamentos.Where(x => x.Tipo == TipoLancamento.Despesa && x.EhRecorrente).Sum(x => x.Valor);
        var despesasVariaveis = lancamentos.Where(x => x.Tipo == TipoLancamento.Despesa && !x.EhRecorrente).Sum(x => x.Valor);

        var saldoAtual = await _contexto.ContasFinanceiras
            .AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId)
            .SumAsync(x => x.SaldoAtual, cancellationToken);

        var dto = new ResumoMensalDto
        {
            SaldoAtual = saldoAtual,
            ReceitasPrevistas = receitas,
            DespesasFixasPrevistas = despesasFixas,
            DespesasVariaveisPrevistas = despesasVariaveis,
            AportesPlanejados = 0,
            ResgatesPlanejados = 0
        };

        dto.SaldoEstimado = dto.SaldoAtual + dto.ReceitasPrevistas - (dto.DespesasFixasPrevistas + dto.DespesasVariaveisPrevistas) + (dto.AportesPlanejados - dto.ResgatesPlanejados);
        return dto;
    }
}
