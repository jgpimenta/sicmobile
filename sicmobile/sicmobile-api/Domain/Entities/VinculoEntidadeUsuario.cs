namespace SicMobile.Api.Domain.Entities;

public class VinculoEntidadeUsuario : BaseEntity
{
    public Guid EntidadeId { get; set; }
    public Entidade Entidade { get; set; } = null!;
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}
