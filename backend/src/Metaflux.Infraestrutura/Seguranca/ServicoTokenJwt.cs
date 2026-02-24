using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Metaflux.Infraestrutura.Configuracoes;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Metaflux.Infraestrutura.Seguranca;

public sealed class ServicoTokenJwt : IServicoTokenJwt
{
    private readonly OpcoesJwt _opcoes;

    public ServicoTokenJwt(IOptions<OpcoesJwt> opcoes)
    {
        _opcoes = opcoes.Value;
    }

    public string GerarAcesso(string usuarioId, string email)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuarioId),
            new(JwtRegisteredClaimNames.Email, email)
        };

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opcoes.Chave));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opcoes.Emissor,
            audience: _opcoes.Publico,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_opcoes.ExpiracaoMinutos),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GerarRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
}
