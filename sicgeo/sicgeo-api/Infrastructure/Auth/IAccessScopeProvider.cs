using Sicgeo.Api.Domain.Enums;

namespace Sicgeo.Api.Infrastructure.Auth;

public interface IAccessScopeProvider
{
    Guid UsuarioId { get; }
    PerfilUsuario Perfil { get; }
    IReadOnlyCollection<Guid> EntidadesPermitidas { get; }
    bool PodeAcessarEntidade(Guid entidadeId);
}