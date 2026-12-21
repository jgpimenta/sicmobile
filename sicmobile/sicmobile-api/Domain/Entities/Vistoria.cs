using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Domain.Entities;

/// Uma visita de fiscalização: quem foi, quando, a qual projeto/instalação e com qual checklist.
/// As respostas do checklist (RespostaVistoria) pertencem a uma Vistoria.
public class Vistoria : BaseEntity
{
    public Guid ProjetoId { get; set; }
    public Projeto Projeto { get; set; } = null!;

    public Guid? InstalacaoId { get; set; }                 // opcional: vistoria de uma instalação específica
    public Instalacao? Instalacao { get; set; }

    public Guid ChecklistId { get; set; }
    public Checklist Checklist { get; set; } = null!;

    public Guid VistoriadorId { get; set; }                 // usuário que realizou a vistoria
    public Usuario Vistoriador { get; set; } = null!;

    public Guid ClientId { get; set; }                      // gerado no app: torna a sincronização idempotente
    public StatusVistoria Status { get; set; } = StatusVistoria.EmAndamento;
    public DateTime DtInicioUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DtConclusaoUtc { get; set; }
    public string? Observacao { get; set; }

    public ICollection<RespostaVistoria> Respostas { get; set; } = new List<RespostaVistoria>();
}
