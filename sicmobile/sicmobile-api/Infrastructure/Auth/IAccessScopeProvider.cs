using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Infrastructure.Auth;

public interface IAccessScopeProvider
{
    Guid UsuarioId { get; }
    PerfilUsuario Perfil { get; }
}