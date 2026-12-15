namespace SicMobile.Api.Domain.Entities;

public class Entidade : BaseEntity
{
    public string Cnpj { get; set; } = string.Empty;
    public string RazaoSocial { get; set; } = string.Empty;
    public string? Sigla { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public ICollection<Projeto> Projetos { get; set; } = new List<Projeto>();
    public ICollection<VinculoEntidadeUsuario> Vinculos { get; set; } = new List<VinculoEntidadeUsuario>();
}
