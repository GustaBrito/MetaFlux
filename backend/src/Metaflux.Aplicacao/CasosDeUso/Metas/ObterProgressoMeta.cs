using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.Dto;
using Metaflux.Dominio.Enumeracoes;

namespace Metaflux.Aplicacao.CasosDeUso.Metas;

public sealed class ObterProgressoMeta
{
    private readonly IRepositorioMeta _repositorioMeta;
    private readonly IRelogioSistema _relogio;

    public ObterProgressoMeta(IRepositorioMeta repositorioMeta, IRelogioSistema relogio)
    {
        _repositorioMeta = repositorioMeta;
        _relogio = relogio;
    }

    public async Task<ProgressoMetaDto?> ExecutarAsync(Guid metaId, CancellationToken cancellationToken)
    {
        var meta = await _repositorioMeta.ObterPorIdAsync(metaId, cancellationToken);
        if (meta is null)
        {
            return null;
        }

        var totalAportes = await _repositorioMeta.SomarAportesDaMetaAsync(metaId, cancellationToken);
        var valorAtual = meta.CalcularProgresso(totalAportes);
        var valorFaltante = Math.Max(0, meta.ValorAlvo - valorAtual);

        var mesesRestantes = Math.Max(1, ((meta.DataAlvo.Year - _relogio.Hoje().Year) * 12) + (meta.DataAlvo.Month - _relogio.Hoje().Month));
        var status = valorAtual >= meta.ValorAlvo
            ? StatusMeta.Concluida
            : meta.DataAlvo < _relogio.Hoje() ? StatusMeta.Atrasada : StatusMeta.EmAndamento;

        return new ProgressoMetaDto
        {
            MetaId = meta.Id,
            ValorAlvo = meta.ValorAlvo,
            ValorAtual = valorAtual,
            ValorFaltante = valorFaltante,
            ValorMensalSugerido = decimal.Round(valorFaltante / mesesRestantes, 2),
            Status = status.ToString()
        };
    }
}
