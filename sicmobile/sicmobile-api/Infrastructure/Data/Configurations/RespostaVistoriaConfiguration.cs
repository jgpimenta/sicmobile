using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SicMobile.Api.Domain.Entities;

namespace SicMobile.Api.Infrastructure.Data.Configurations;

public class RespostaVistoriaConfiguration : IEntityTypeConfiguration<RespostaVistoria>
{
    public void Configure(EntityTypeBuilder<RespostaVistoria> builder)
    {
        // Legado: só as respostas anteriores à v4.0 têm vistoria.
        builder.HasOne(r => r.Vistoria).WithMany(v => v.Respostas)
            .HasForeignKey(r => r.VistoriaId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.ItemChecklist).WithMany(i => i.Respostas)
            .HasForeignKey(r => r.ItemChecklistId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Usuario).WithMany()
            .HasForeignKey(r => r.UsuarioId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.ClientId).IsUnique();
        builder.HasIndex(r => new { r.VistoriaId, r.ItemChecklistId }).IsUnique();

        builder.Property(r => r.Justificativa).HasMaxLength(2000);
        builder.Property(r => r.MotivoReprovacao).HasMaxLength(1000);
    }
}
