using Metaflux.Aplicacao.CasosDeUso.Metas;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Dominio.Entidades;

namespace Metaflux.TestesUnidade;

public sealed class MetaFinanceiraTests
{
    [Fact]
    public void DeveSomarValorInicialComAportesNoProgresso()
    {
        var meta = new MetaFinanceira
        {
            ValorInicial = 100m,
            ValorAlvo = 1000m
        };

        var progresso = meta.CalcularProgresso(250m);

        Assert.Equal(350m, progresso);
    }
}
