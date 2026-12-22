using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

/// Execução de uma tarefa: foto enviada ou "Não foi possível executar" com justificativa.
/// Quando o criador reprova, a execução fica como histórico (Ativo = false) e a tarefa recebe outra.
public class RespostaVistoria : BaseEntity
{
    public Guid ItemChecklistId { get; set; }
    public ItemChecklist ItemChecklist { get; set; } = null!;
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public Guid ClientId { get; set; }                      // gerado no app: reenviar não duplica a execução
    public ResultadoExecucao? Resultado { get; set; }       // nulo só em respostas anteriores à v4.0
    public string? Justificativa { get; set; }
    public string? Observacao { get; set; }
    public string? MotivoReprovacao { get; set; }
    public DateTime DtRespostaUtc { get; set; }
    public ICollection<FotoEvidencia> Fotos { get; set; } = new List<FotoEvidencia>();

    // Legado (antes da v4.0): mantidos só para não apagar dados já gravados. A API não usa mais.
    public Guid? VistoriaId { get; set; }
    public Vistoria? Vistoria { get; set; }
    public ValorResposta? Valor { get; set; }
    public string? Constatacao { get; set; }
}
