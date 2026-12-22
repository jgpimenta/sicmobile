using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

/// Corpo do POST /api/projeto. NumeroProcesso é o identificador do projeto e Objeto é o título.
/// O número sicmobile é gerado pelo banco; Id, Status etc. não podem ser definidos pelo cliente.
public sealed record CriarProjetoDto(
    [Required, MaxLength(100)] string NumeroProcesso,
    [Required] string Objeto,
    DateTime? DtPrevistaInicio,
    DateTime? DtPrevistaFim)
{
    public Projeto ParaEntidade() => new()
    {
        NumeroProcesso = NumeroProcesso.Trim(),
        Objeto = Objeto.Trim(),
        Status = StatusProjeto.Ativo,
        DtPrevistaInicio = DtPrevistaInicio,
        DtPrevistaFim = DtPrevistaFim
    };
}
