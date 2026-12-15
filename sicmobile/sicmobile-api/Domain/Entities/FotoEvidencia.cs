namespace SicMobile.Api.Domain.Entities;

public class FotoEvidencia : BaseEntity
{
    public Guid RespostaVistoriaId { get; set; }
    public Guid ClientId { get; set; }
    public string CaminhoArquivo { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime DtHoraUtc { get; set; }
    public string HashSha256 { get; set; } = string.Empty;
    public double? DistanciaInstalacaoMetros { get; set; }
}
