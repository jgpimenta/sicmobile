using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

/// Sem CPF: a tela de escolha dos executores não precisa dele.
public sealed record UsuarioResumoDto(Guid Id, string Nome, string Email, PerfilUsuario Perfil);

/// Linha da tela de cadastro. PodeEditar: só um Admin altera outro Admin.
public sealed record UsuarioListaDto(
    Guid Id, string Nome, string Email, string CpfMascarado, PerfilUsuario Perfil,
    bool Ativo, bool JaAcessou, bool PodeEditar);

/// CPF completo, só para o formulário de edição.
public sealed record UsuarioDto(
    Guid Id, string Nome, string Email, string? Telefone, string Cpf, PerfilUsuario Perfil,
    bool Ativo, bool JaAcessou, bool EhVoce);

public sealed record CriarUsuarioDto(
    [Required, MaxLength(14)] string Cpf,
    [Required, MaxLength(200)] string Nome,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [MaxLength(20)] string? Telefone,
    [Required, EnumDataType(typeof(PerfilUsuario))] PerfilUsuario? Perfil);

public sealed record AtualizarUsuarioDto(
    [Required, MaxLength(14)] string Cpf,
    [Required, MaxLength(200)] string Nome,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [MaxLength(20)] string? Telefone,
    [Required, EnumDataType(typeof(PerfilUsuario))] PerfilUsuario? Perfil,
    [Required] bool? Ativo);
