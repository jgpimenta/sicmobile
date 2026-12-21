using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

/// ClientId é gerado no app: repetir o mesmo POST devolve a mesma vistoria (sincronização idempotente).
public sealed record IniciarVistoriaDto(
    [Required] Guid ClientId,
    [Required] Guid ProjetoId,
    [Required] Guid ChecklistId,
    Guid? InstalacaoId,
    [MaxLength(2000)] string? Observacao);

public sealed record RespostaEntradaDto(
    [Required] Guid ClientId,
    [Required] Guid ItemChecklistId,
    [Required] ValorResposta Valor,
    [MaxLength(2000)] string? Constatacao,
    [MaxLength(2000)] string? Observacao,
    DateTime? DtRespostaUtc);

public sealed record SalvarRespostasDto([Required, MinLength(1)] List<RespostaEntradaDto> Respostas);

public sealed record FinalizarVistoriaDto([MaxLength(2000)] string? Observacao);

public sealed record RespostaDto(
    Guid Id, Guid ClientId, Guid ItemChecklistId, ValorResposta Valor,
    string? Constatacao, string? Observacao, DateTime DtRespostaUtc, int QtdFotos);

public sealed record VistoriaResumoDto(
    Guid Id, Guid ClientId, Guid ProjetoId, Guid? InstalacaoId, Guid ChecklistId,
    Guid VistoriadorId, string NomeVistoriador, StatusVistoria Status,
    DateTime DtInicioUtc, DateTime? DtConclusaoUtc);

public sealed record VistoriaDto(
    Guid Id, Guid ClientId, Guid ProjetoId, Guid? InstalacaoId, Guid ChecklistId,
    Guid VistoriadorId, string NomeVistoriador, StatusVistoria Status,
    DateTime DtInicioUtc, DateTime? DtConclusaoUtc, string? Observacao,
    List<RespostaDto> Respostas);
