using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

/// Sem CPF: a tela de escolha dos executores não precisa dele.
public sealed record UsuarioResumoDto(Guid Id, string Nome, string Email, PerfilUsuario Perfil);
