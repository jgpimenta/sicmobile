using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Infrastructure.Data.Configurations;

public class ProjetoConfiguration : IEntityTypeConfiguration<Projeto>
{
    public void Configure(EntityTypeBuilder<Projeto> builder)
    {
        // O banco gera o número (sequência), então dois cadastros simultâneos nunca recebem o mesmo.
        builder.Property(p => p.NumeroSicmobile)
            .HasDefaultValueSql($"NEXT VALUE FOR [{SicMobileDbContext.SequenciaNumeroSicmobile}]");
        builder.HasIndex(p => p.NumeroSicmobile).IsUnique();
    }
}
