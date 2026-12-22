using System.ComponentModel.DataAnnotations;
using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Application.DTOs;

/// Corpo multipart/form-data do envio da foto.
/// ClientId é gerado no app: repetir o mesmo envio não cria outra execução.
public sealed class EnviarFotoDto
{
    [Required] public Guid? ClientId { get; init; }
    [Required] public IFormFile? Arquivo { get; init; }
    [Required, Range(-90d, 90d)] public double? Latitude { get; init; }
    [Required, Range(-180d, 180d)] public double? Longitude { get; init; }
    [MaxLength(2000)] public string? Observacao { get; init; }
}

public sealed record NaoFoiPossivelExecutarDto(
    [Required] Guid? ClientId,
    [Required, MaxLength(2000)] string Justificativa);

public sealed record ReprovarTarefaDto([Required, MaxLength(1000)] string Motivo);

public sealed record FotoDto(Guid Id, double Latitude, double Longitude, DateTime DtHoraUtc, string HashSha256);

public sealed record ExecucaoDto(
    Guid Id, Guid ClientId, ResultadoExecucao? Resultado, string? Justificativa, string? Observacao,
    Guid ExecutorId, string NomeExecutor, DateTime DtRespostaUtc, List<FotoDto> Fotos);
