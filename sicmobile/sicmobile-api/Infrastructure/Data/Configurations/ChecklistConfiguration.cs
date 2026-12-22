using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SicMobile.Api.Domain.Entities;

namespace SicMobile.Api.Infrastructure.Data.Configurations;

public class ChecklistConfiguration : IEntityTypeConfiguration<Checklist>
{
    public void Configure(EntityTypeBuilder<Checklist> builder)
    {
        builder.Property(c => c.Nome).HasMaxLength(200);
        builder.Property(c => c.Versao).IsRowVersion();

        builder.HasOne(c => c.CriadoPor).WithMany()
            .HasForeignKey(c => c.CriadoPorId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ChecklistExecutorConfiguration : IEntityTypeConfiguration<ChecklistExecutor>
{
    public void Configure(EntityTypeBuilder<ChecklistExecutor> builder)
    {
        builder.ToTable("ChecklistExecutores");

        builder.HasOne(e => e.Checklist).WithMany(c => c.Executores)
            .HasForeignKey(e => e.ChecklistId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Usuario).WithMany()
            .HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.ChecklistId, e.UsuarioId }).IsUnique();
    }
}

public class ItemChecklistConfiguration : IEntityTypeConfiguration<ItemChecklist>
{
    public void Configure(EntityTypeBuilder<ItemChecklist> builder)
    {
        builder.Property(i => i.MotivoReprovacao).HasMaxLength(1000);
        builder.Property(i => i.Versao).IsRowVersion();
    }
}
