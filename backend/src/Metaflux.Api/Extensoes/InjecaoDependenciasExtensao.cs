using Metaflux.Infraestrutura.Configuracoes;
using Metaflux.Infraestrutura.Persistencia;
using Metaflux.Infraestrutura.Seguranca;
using Metaflux.Infraestrutura;
using Metaflux.Infraestrutura.Repositorios;
using Metaflux.Aplicacao.Contratos;
using Metaflux.Aplicacao.CasosDeUso.Lancamentos;
using Metaflux.Aplicacao.CasosDeUso.ResumoMensal;
using Metaflux.Aplicacao.CasosDeUso.Metas;
using Metaflux.Aplicacao.CasosDeUso.Investimentos;
using Metaflux.Aplicacao.CasosDeUso.Autenticacao;
using FluentValidation;
using Metaflux.Aplicacao.Validacoes;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Metaflux.Api.Extensoes;

public static class InjecaoDependenciasExtensao
{
    public static IServiceCollection AdicionarDependenciasMetaflux(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MetafluxDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("PostgreSql")));

        services.Configure<OpcoesJwt>(configuration.GetSection(OpcoesJwt.Secao));

        var chave = configuration.GetSection(OpcoesJwt.Secao)["Chave"] ?? "metaflux-chave-dev-super-secreta";
        var emissor = configuration.GetSection(OpcoesJwt.Secao)["Emissor"] ?? "metaflux-api";
        var publico = configuration.GetSection(OpcoesJwt.Secao)["Publico"] ?? "metaflux-web";

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = emissor,
                    ValidAudience = publico,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave))
                };
            });

        services.AddAuthorization();

        services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
        services.AddScoped<IRepositorioLancamento, RepositorioLancamento>();
        services.AddScoped<IRepositorioMeta, RepositorioMeta>();
        services.AddScoped<IRepositorioInvestimento, RepositorioInvestimento>();

        services.AddSingleton<IRelogioSistema, RelogioSistema>();
        services.AddScoped<IServicoTokenJwt, ServicoTokenJwt>();
        services.AddScoped<IServicoSenha, ServicoSenha>();

        services.AddScoped<RegistrarUsuario>();
        services.AddScoped<EntrarUsuario>();
        services.AddScoped<AtualizarTokenUsuario>();

        services.AddScoped<CriarLancamento>();
        services.AddScoped<AtualizarLancamento>();
        services.AddScoped<ListarLancamentos>();
        services.AddScoped<ObterResumoMensal>();
        services.AddScoped<CriarMeta>();
        services.AddScoped<ObterProgressoMeta>();
        services.AddScoped<RegistrarAporte>();
        services.AddScoped<RegistrarResgate>();

        services.AddValidatorsFromAssemblyContaining<LancamentoEntradaDtoValidador>();

        return services;
    }
}
