namespace SicMobile.Api.Domain.Entities;

public class Instalacao : BaseEntity
{
    public Guid ProjetoId { get; set; }
    public string Nome { get; set; } = string.Empty;        // Poço, Quadra, Edificação...
    public string TipoSistema { get; set; } = string.Empty;
    public double? Latitude { get; set; }                    // ponto de referência p/ validação geográfica
    public double? Longitude { get; set; }
}
