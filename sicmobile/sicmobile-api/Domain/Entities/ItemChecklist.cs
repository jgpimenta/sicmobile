using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

/// Tarefa do checklist: um objeto ou lugar a fotografar, descrito em Pergunta.
public class ItemChecklist : BaseEntity
{
    public Guid ChecklistId { get; set; }
    public GrupoItemChecklist Grupo { get; set; }
    public string Pergunta { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public SituacaoItem Situacao { get; set; } = SituacaoItem.Pendente;
    public DateTime? DtValidacaoUtc { get; set; }
    public string? MotivoReprovacao { get; set; }           // preenchido quando a tarefa volta a pendente
    public byte[] Versao { get; set; } = [];                // rowversion: só a primeira foto conclui a tarefa
    public ICollection<RespostaVistoria> Respostas { get; set; } = new List<RespostaVistoria>();
    public bool EhCritico => Grupo == GrupoItemChecklist.Critico;
}
