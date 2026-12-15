using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SicMobile.Api.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SicMobile.Api.Infrastructure.Auth;

public sealed class JwtTokenService(IOptions<JwtOptions> options)
{
    /// Emite o token próprio do SICMOBILE, assinado com Jwt:SigningKey.
    /// Os claims "perfil" e "entidade_id" são lidos por HttpAccessScopeProvider.
    public string GerarToken(Usuario usuario, IEnumerable<Guid> entidades)
    {
        var jwt = options.Value;
        var agora = DateTime.UtcNow;

        var claims = new List<Claim>
        {
            new(SicMobileClaims.UserId, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("name", usuario.Nome),
            new("email", usuario.Email),
            new(SicMobileClaims.Perfil, usuario.Perfil.ToString())
        };

        claims.AddRange(entidades.Select(id => new Claim(SicMobileClaims.EntidadeId, id.ToString())));

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey));

        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            notBefore: agora,
            expires: agora.AddHours(jwt.ExpirationHours),
            signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}