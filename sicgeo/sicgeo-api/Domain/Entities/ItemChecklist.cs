using Sicgeo.Api.Domain.Enums;

namespace Sicgeo.Api.Domain.Entities;

public class ItemChecklist : BaseEntity
{
    public Guid ChecklistId { get; set; }
    public GrupoItemChecklist Grupo { get; set; }
    public string Pergunta { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public bool EhCritico => Grupo == GrupoItemChecklist.Critico;
}
