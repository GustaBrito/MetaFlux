using Metaflux.Dominio.Excecoes;

namespace Metaflux.Dominio.ObjetosValor;

public sealed record PeriodoMensal
{
    public int Ano { get; }
    public int Mes { get; }

    public PeriodoMensal(int ano, int mes)
    {
        if (mes is < 1 or > 12)
        {
            throw new ExcecaoDominio("Mes invalido.");
        }

        Ano = ano;
        Mes = mes;
    }

    public DateOnly Inicio => new(Ano, Mes, 1);
    public DateOnly Fim => new DateOnly(Ano, Mes, DateTime.DaysInMonth(Ano, Mes));
}
