using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SicMobile.Api.Domain.Entities;

namespace SicMobile.Api.Infrastructure.Data.Configurations;

public class RespostaVistoriaConfiguration : IEntityTypeConfiguration<RespostaVistoria>
{
    public void Configure(EntityTypeBuilder<RespostaVistoria> builder)
    {
        // Apagar uma vistoria apaga suas respostas (e as fotos, pela FK já existente).
        builder.HasOne(r => r.Vistoria).WithMany(v => v.Respostas)
            .HasForeignKey(r => r.VistoriaId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.ItemChecklist).WithMany()
            .HasForeignKey(r => r.ItemChecklistId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Usuario).WithMany()
            .HasForeignKey(r => r.UsuarioId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.ClientId).IsUnique();
        // Uma resposta por item em cada vistoria.
        builder.HasIndex(r => new { r.VistoriaId, r.ItemChecklistId }).IsUnique();
    }
}
