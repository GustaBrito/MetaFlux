using Metaflux.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Metaflux.Infraestrutura.Persistencia;

public sealed class MetafluxDbContext : DbContext
{
    public MetafluxDbContext(DbContextOptions<MetafluxDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<ContaFinanceira> ContasFinanceiras => Set<ContaFinanceira>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Lancamento> Lancamentos => Set<Lancamento>();
    public DbSet<LancamentoRecorrente> LancamentosRecorrentes => Set<LancamentoRecorrente>();
    public DbSet<MetaFinanceira> MetasFinanceiras => Set<MetaFinanceira>();
    public DbSet<Investimento> Investimentos => Set<Investimento>();
    public DbSet<MovimentacaoInvestimento> MovimentacoesInvestimento => Set<MovimentacaoInvestimento>();
    public DbSet<RefreshTokenUsuario> RefreshTokensUsuarios => Set<RefreshTokenUsuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MetafluxDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
