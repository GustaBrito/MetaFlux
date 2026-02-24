using Metaflux.Dominio.Excecoes;

namespace Metaflux.Dominio.ObjetosValor;

public readonly record struct Dinheiro(decimal Valor, string Moeda)
{
    public static Dinheiro Criar(decimal valor, string moeda)
    {
        if (string.IsNullOrWhiteSpace(moeda))
        {
            throw new ExcecaoDominio("Moeda obrigatoria.");
        }

        return new Dinheiro(decimal.Round(valor, 2), moeda.ToUpperInvariant());
    }
}
