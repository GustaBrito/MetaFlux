using Metaflux.Dominio.Entidades;
using Metaflux.Dominio.Enumeracoes;

namespace Metaflux.Aplicacao.Dto;

public sealed class LancamentoEntradaDto
{
    public Guid UsuarioId { get; set; }
    public TipoLancamento Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateOnly Data { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public Guid CategoriaId { get; set; }
    public Guid ContaId { get; set; }
    public bool EhRecorrente { get; set; }
    public Guid? RecorrenciaId { get; set; }

    public Lancamento ParaEntidade() => new()
    {
        Id = Guid.NewGuid(),
        UsuarioId = UsuarioId,
        Tipo = Tipo,
        Valor = Valor,
        Data = Data,
        Descricao = Descricao,
        CategoriaId = CategoriaId,
        ContaId = ContaId,
        EhRecorrente = EhRecorrente,
        RecorrenciaId = RecorrenciaId
    };
}
