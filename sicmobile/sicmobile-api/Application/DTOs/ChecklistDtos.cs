using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

public sealed record ItemChecklistEntradaDto(
    [Required] GrupoItemChecklist Grupo,
    [Required, MaxLength(1000)] string Pergunta,
    int? Ordem);

public sealed record CriarChecklistDto(
    [Required] Guid ProjetoId,
    [Required, MaxLength(50)] string Codigo,
    List<ItemChecklistEntradaDto>? Itens);

public sealed record ItemChecklistDto(Guid Id, GrupoItemChecklist Grupo, string Pergunta, int Ordem, bool EhCritico);

public sealed record ChecklistResumoDto(Guid Id, Guid ProjetoId, string Codigo, DateTime DtGeracao, int QtdItens);

public sealed record ChecklistDto(Guid Id, Guid ProjetoId, string Codigo, DateTime DtGeracao, List<ItemChecklistDto> Itens);
