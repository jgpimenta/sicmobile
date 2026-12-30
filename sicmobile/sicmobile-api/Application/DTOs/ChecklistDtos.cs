using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

public sealed record ItemChecklistEntradaDto(
    [EnumDataType(typeof(GrupoItemChecklist))] GrupoItemChecklist Grupo,
    [Required, MaxLength(1000)] string Pergunta,
    int? Ordem);

/// Codigo é opcional: sem ele, a API gera um a partir do número sicmobile do projeto.
public sealed record CriarChecklistDto(
    [Required] Guid ProjetoId,
    [Required, MaxLength(200)] string Nome,
    [Required] DateOnly DataEntrega,
    [Required, MinLength(1)] List<Guid> ExecutoresIds,
    [Required, MinLength(1)] List<ItemChecklistEntradaDto> Itens,
    [MaxLength(50)] string? Codigo);

/// As listas de executores e de itens enviadas substituem as atuais: item sem Id é novo, e o que não vier é removido.
/// Versao é a devolvida na consulta. Se alguém alterou o checklist depois dela, a API recusa com 409.
public sealed record AtualizarChecklistDto(
    [Required, MaxLength(200)] string Nome,
    [Required] DateOnly DataEntrega,
    [Required, MinLength(1)] List<Guid> ExecutoresIds,
    [Required, MinLength(1)] List<ItemChecklistEdicaoDto> Itens,
    [Required] byte[] Versao);

public sealed record ItemChecklistEdicaoDto(
    Guid? Id,
    [EnumDataType(typeof(GrupoItemChecklist))] GrupoItemChecklist Grupo,
    [Required, MaxLength(1000)] string Pergunta);

public sealed record ItemChecklistDto(
    Guid Id, GrupoItemChecklist Grupo, string Pergunta, int Ordem, bool EhCritico,
    SituacaoItem Situacao, DateTime? DtValidacaoUtc, string? MotivoReprovacao, ExecucaoDto? Execucao);

public sealed record ExecutorDto(Guid UsuarioId, string Nome);

public sealed record ChecklistResumoDto(
    Guid Id, Guid ProjetoId, int NumeroSicmobile, string TituloProjeto, string Codigo, string Nome,
    DateOnly? DataEntrega, SituacaoChecklist Situacao, Guid? CriadoPorId, string? NomeCriador, bool CriadoPorVoce,
    DateTime DtGeracao, int QtdItens, int QtdConcluidos, int QtdValidados);

public sealed record ChecklistDto(
    Guid Id, Guid ProjetoId, string TituloProjeto, string Codigo, string Nome, DateOnly? DataEntrega,
    SituacaoChecklist Situacao, Guid? CriadoPorId, string? NomeCriador, bool CriadoPorVoce, bool PodeEditar,
    DateTime DtGeracao, DateTime? DtValidacaoFinalUtc, byte[] Versao,
    List<ExecutorDto> Executores, List<ItemChecklistDto> Itens);
