using Metaflux.Api.Controllers;
using Metaflux.Aplicacao.CasosDeUso.Lancamentos;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Entidades;
using Metaflux.Dominio.Enumeracoes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.TestesIntegracao;

public sealed class ControllersFluxoTests
{
    [Fact]
    public async Task Lancamentos_Listar_DeveRetornarBadRequest_QuandoPeriodoInvalido()
    {
        var repositorio = new RepositorioLancamentoFalso();
        var controller = new LancamentosController();

        var resultado = await controller.Listar(new ListarLancamentos(repositorio), Guid.NewGuid(), "2026-99", null, null, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(resultado);
    }

    [Fact]
    public async Task Lancamentos_Atualizar_DeveRetornarNotFound_QuandoNaoExiste()
    {
        var repositorio = new RepositorioLancamentoFalso();
        var controller = new LancamentosController();

        var resultado = await controller.Atualizar(Guid.NewGuid(), new AtualizarLancamento(repositorio), NovaEntradaLancamento(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Lancamentos_Excluir_DeveRetornarNoContent_ERegistrarRemocao()
    {
        var repositorio = new RepositorioLancamentoFalso();
        var controller = new LancamentosController();
        var id = Guid.NewGuid();

        var resultado = await controller.Excluir(id, repositorio, CancellationToken.None);

        Assert.IsType<NoContentResult>(resultado);
        Assert.Contains(id, repositorio.IdsRemovidos);
    }

    [Fact]
    public async Task Investimentos_Criar_DevePersistirERetornarCreated()
    {
        var repositorio = new RepositorioInvestimentoFalso();
        var controller = new InvestimentosController();

        var resultado = await controller.Criar(
            new InvestimentoEntradaDto
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "Tesouro",
                RendimentoPercentualMensal = 0.8m
            },
            repositorio,
            CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(resultado);
        Assert.Single(repositorio.Investimentos);
        Assert.NotNull(created.Value);
    }

    [Fact]
    public async Task Metas_Aporte_DeveRetornarNotFound_QuandoMetaNaoExiste()
    {
        var repositorioMeta = new RepositorioMetaFalso();
        var repositorioLancamento = new RepositorioLancamentoFalso();
        var controller = new MetasController();

        var resultado = await controller.Aporte(
            Guid.NewGuid(),
            new AporteMetaEntradaDto
            {
                UsuarioId = Guid.NewGuid(),
                Valor = 120,
                Data = new DateOnly(2026, 2, 1),
                CategoriaId = Guid.NewGuid(),
                ContaId = Guid.NewGuid()
            },
            repositorioMeta,
            repositorioLancamento,
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Metas_Aporte_DeveCriarLancamentoVinculado_QuandoMetaExiste()
    {
        var metaId = Guid.NewGuid();
        var repositorioMeta = new RepositorioMetaFalso();
        repositorioMeta.Metas.Add(new MetaFinanceira
        {
            Id = metaId,
            UsuarioId = Guid.NewGuid(),
            Titulo = "Reserva",
            ValorAlvo = 1000,
            ValorInicial = 0,
            DataAlvo = new DateOnly(2026, 12, 31)
        });

        var repositorioLancamento = new RepositorioLancamentoFalso();
        var controller = new MetasController();

        var resultado = await controller.Aporte(
            metaId,
            new AporteMetaEntradaDto
            {
                UsuarioId = Guid.NewGuid(),
                Valor = 150,
                Data = new DateOnly(2026, 2, 15),
                CategoriaId = Guid.NewGuid(),
                ContaId = Guid.NewGuid(),
                Descricao = "Aporte"
            },
            repositorioMeta,
            repositorioLancamento,
            CancellationToken.None);

        Assert.IsType<CreatedResult>(resultado);
        var criado = Assert.Single(repositorioLancamento.LancamentosCriados);
        Assert.Equal(metaId, criado.RecorrenciaId);
        Assert.Equal(TipoLancamento.Despesa, criado.Tipo);
    }

    private static LancamentoEntradaDto NovaEntradaLancamento() => new()
    {
        UsuarioId = Guid.NewGuid(),
        Tipo = TipoLancamento.Despesa,
        Valor = 10,
        Data = new DateOnly(2026, 2, 1),
        Descricao = "Teste",
        CategoriaId = Guid.NewGuid(),
        ContaId = Guid.NewGuid(),
        EhRecorrente = false,
        RecorrenciaId = null
    };

    private sealed class RepositorioLancamentoFalso : IRepositorioLancamento
    {
        public List<Guid> IdsRemovidos { get; } = [];
        public List<Lancamento> LancamentosCriados { get; } = [];

        public Task CriarAsync(Lancamento lancamento, CancellationToken cancellationToken)
        {
            LancamentosCriados.Add(lancamento);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Lancamento lancamento, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<Lancamento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult<Lancamento?>(null);
        }

        public Task<IReadOnlyCollection<LancamentoSaidaDto>> ListarAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken)
        {
            IReadOnlyCollection<LancamentoSaidaDto> vazio = [];
            return Task.FromResult(vazio);
        }

        public Task RemoverAsync(Guid id, CancellationToken cancellationToken)
        {
            IdsRemovidos.Add(id);
            return Task.CompletedTask;
        }

        public Task<ResumoMensalDto> ObterResumoMensalAsync(Guid usuarioId, int ano, int mes, CancellationToken cancellationToken)
        {
            return Task.FromResult(new ResumoMensalDto());
        }
    }

    private sealed class RepositorioMetaFalso : IRepositorioMeta
    {
        public List<MetaFinanceira> Metas { get; } = [];

        public Task CriarAsync(MetaFinanceira meta, CancellationToken cancellationToken)
        {
            Metas.Add(meta);
            return Task.CompletedTask;
        }

        public Task<MetaFinanceira?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Metas.FirstOrDefault(x => x.Id == id));
        }

        public Task<IReadOnlyCollection<MetaFinanceira>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken)
        {
            IReadOnlyCollection<MetaFinanceira> dados = Metas.Where(x => x.UsuarioId == usuarioId).ToList();
            return Task.FromResult(dados);
        }

        public Task<decimal> SomarAportesDaMetaAsync(Guid metaId, CancellationToken cancellationToken)
        {
            return Task.FromResult(0m);
        }
    }

    private sealed class RepositorioInvestimentoFalso : IRepositorioInvestimento
    {
        public List<Investimento> Investimentos { get; } = [];

        public Task CriarAsync(Investimento investimento, CancellationToken cancellationToken)
        {
            Investimentos.Add(investimento);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyCollection<Investimento>> ListarAsync(Guid usuarioId, CancellationToken cancellationToken)
        {
            IReadOnlyCollection<Investimento> dados = Investimentos.Where(x => x.UsuarioId == usuarioId).ToList();
            return Task.FromResult(dados);
        }

        public Task<Investimento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Investimentos.FirstOrDefault(x => x.Id == id));
        }

        public Task CriarMovimentacaoAsync(MovimentacaoInvestimento movimentacao, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
