using SicMobile.Api.Domain.Enums;
using System.Security.Claims;

namespace SicMobile.Api.Infrastructure.Auth;

public sealed class HttpAccessScopeProvider(IHttpContextAccessor accessor) : IAccessScopeProvider
{
    private ClaimsPrincipal Usuario =>
        accessor.HttpContext?.User
        ?? throw new UnauthorizedAccessException("Contexto HTTP indisponível.");

    public Guid UsuarioId => Usuario.ObterUsuarioId();

    public PerfilUsuario Perfil
    {
        get
        {
            var valor = Usuario.FindFirst(SicMobileClaims.Perfil)?.Value;
            return Enum.TryParse<PerfilUsuario>(valor, out var perfil)
                ? perfil
                : throw new UnauthorizedAccessException("Perfil ausente ou inválido no token.");
        }
    }

    public IReadOnlyCollection<Guid> EntidadesPermitidas =>
        Usuario.FindAll(SicMobileClaims.EntidadeId)
               .Select(c => Guid.TryParse(c.Value, out var id) ? id : Guid.Empty)
               .Where(id => id != Guid.Empty)
               .ToList();

    public bool PodeAcessarEntidade(Guid entidadeId) =>
        Perfil is PerfilUsuario.Admin or PerfilUsuario.Gestao
        || EntidadesPermitidas.Contains(entidadeId);
}