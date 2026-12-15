using System.Security.Claims;

namespace SicMobile.Api.Infrastructure.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid ObterUsuarioId(this ClaimsPrincipal user)
    {
        var valor = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? user.FindFirst("sub")?.Value
                 ?? throw new UnauthorizedAccessException("Usuário não autenticado.");

        return Guid.TryParse(valor, out var id)
            ? id
            : throw new UnauthorizedAccessException("ID de usuário inválido no token.");
    }
}
