using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SicMobile.Api.Domain.Entities;

namespace SicMobile.Api.Infrastructure.Data.Configurations;

public class VistoriaConfiguration : IEntityTypeConfiguration<Vistoria>
{
    public void Configure(EntityTypeBuilder<Vistoria> builder)
    {
        builder.ToTable("Vistorias");

        // Restrict em todas as FKs: o SQL Server não aceita vários caminhos de cascata
        // (Projeto -> Checklist/Instalacao -> Vistoria), e vistoria é evidência, não deve sumir em cascata.
        builder.HasOne(v => v.Projeto).WithMany()
            .HasForeignKey(v => v.ProjetoId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Instalacao).WithMany()
            .HasForeignKey(v => v.InstalacaoId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Checklist).WithMany()
            .HasForeignKey(v => v.ChecklistId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Vistoriador).WithMany()
            .HasForeignKey(v => v.VistoriadorId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(v => v.ClientId).IsUnique();
        builder.HasIndex(v => new { v.ProjetoId, v.Status });

        builder.Property(v => v.Observacao).HasMaxLength(2000);
    }
}
