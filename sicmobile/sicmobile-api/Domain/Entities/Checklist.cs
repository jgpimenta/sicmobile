namespace SicMobile.Api.Domain.Entities;

public class Checklist : BaseEntity
{
    public Guid ProjetoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public DateTime DtGeracao { get; set; } = DateTime.UtcNow;
    public ICollection<ItemChecklist> Itens { get; set; } = new List<ItemChecklist>();
}
