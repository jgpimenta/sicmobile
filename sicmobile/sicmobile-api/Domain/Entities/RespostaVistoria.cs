using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

public class RespostaVistoria : BaseEntity
{
    public Guid ItemChecklistId { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid ClientId { get; set; }                      // gerado no app: torna a sincronização idempotente
    public ValorResposta Valor { get; set; }
    public string? Constatacao { get; set; }
    public string? Observacao { get; set; }
    public DateTime DtRespostaUtc { get; set; }
    public ICollection<FotoEvidencia> Fotos { get; set; } = new List<FotoEvidencia>();
}
