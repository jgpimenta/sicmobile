using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

public class Checklist : BaseEntity
{
    public Guid ProjetoId { get; set; }
    public Projeto Projeto { get; set; } = null!;
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public DateOnly? DataEntrega { get; set; }              // nulo só em checklists anteriores à v4.0
    public Guid? CriadoPorId { get; set; }                  // quem valida as tarefas e a finalização
    public Usuario? CriadoPor { get; set; }
    public SituacaoChecklist Situacao { get; set; } = SituacaoChecklist.EmAndamento;
    public DateTime DtGeracao { get; set; } = DateTime.UtcNow;
    public DateTime? DtValidacaoFinalUtc { get; set; }
    public byte[] Versao { get; set; } = [];                // rowversion: detecta alterações simultâneas
    public ICollection<ItemChecklist> Itens { get; set; } = new List<ItemChecklist>();
    public ICollection<ChecklistExecutor> Executores { get; set; } = new List<ChecklistExecutor>();
}
