using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Cpf { get; set; } = string.Empty;
    public string GovBrSub { get; set; } = string.Empty;   // identificador "sub" do Gov.br
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Usuario;
    public ICollection<VinculoEntidadeUsuario> Vinculos { get; set; } = new List<VinculoEntidadeUsuario>();
}
