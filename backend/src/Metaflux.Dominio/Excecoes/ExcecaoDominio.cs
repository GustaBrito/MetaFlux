namespace Metaflux.Dominio.Excecoes;

public sealed class ExcecaoDominio : Exception
{
    public ExcecaoDominio(string mensagem) : base(mensagem)
    {
    }
}
