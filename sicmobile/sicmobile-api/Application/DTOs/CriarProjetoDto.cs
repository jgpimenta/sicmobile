using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Entities;

namespace SicMobile.Api.Application.DTOs;

/// Corpo do POST /api/projeto. Usar um DTO evita que o [ApiController] exija a navegação
/// "Entidade" (não anulável na entidade Projeto) e impede o cliente de definir Id, Status etc.
public sealed record CriarProjetoDto(
    [Required] Guid EntidadeId,
    [Required, MaxLength(100)] string NumeroProcesso,
    [Required] string Objeto,
    DateTime? DtPrevistaInicio,
    DateTime? DtPrevistaFim)
{
    public Projeto ParaEntidade() => new()
    {
        EntidadeId = EntidadeId,
        NumeroProcesso = NumeroProcesso.Trim(),
        Objeto = Objeto.Trim(),
        DtPrevistaInicio = DtPrevistaInicio,
        DtPrevistaFim = DtPrevistaFim
    };
}
