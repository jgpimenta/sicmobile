using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

public class Projeto : BaseEntity
{
    public Guid EntidadeId { get; set; }
    public Entidade Entidade { get; set; } = null!;
    public string NumeroProcesso { get; set; } = string.Empty;
    public string Objeto { get; set; } = string.Empty;
    public StatusProjeto Status { get; set; } = StatusProjeto.Rascunho;
    public DateTime? DtPrevistaInicio { get; set; }
    public DateTime? DtPrevistaFim { get; set; }
    public ICollection<Instalacao> Instalacoes { get; set; } = new List<Instalacao>();
    public ICollection<Checklist> Checklists { get; set; } = new List<Checklist>();
}