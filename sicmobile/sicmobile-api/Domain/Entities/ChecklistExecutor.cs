namespace SicMobile.Api.Domain.Entities;

/// Usuário designado para executar um checklist. Havendo mais de um, todos dividem a mesma lista.
public class ChecklistExecutor : BaseEntity
{
    public Guid ChecklistId { get; set; }
    public Checklist Checklist { get; set; } = null!;
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}
