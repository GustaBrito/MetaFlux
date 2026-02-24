using FluentValidation;
using Metaflux.Aplicacao.Dto;

namespace Metaflux.Aplicacao.Validacoes;

public sealed class LancamentoEntradaDtoValidador : AbstractValidator<LancamentoEntradaDto>
{
    public LancamentoEntradaDtoValidador()
    {
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Valor).GreaterThan(0);
        RuleFor(x => x.Descricao).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CategoriaId).NotEmpty();
        RuleFor(x => x.ContaId).NotEmpty();
    }
}
