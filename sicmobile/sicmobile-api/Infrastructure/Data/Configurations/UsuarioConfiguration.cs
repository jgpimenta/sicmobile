using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SicMobile.Api.Domain.Entities;

namespace SicMobile.Api.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        // Só os 11 dígitos, como o Gov.br envia. O login procura o usuário por este campo.
        builder.Property(u => u.Cpf).HasMaxLength(11).IsUnicode(false);
        builder.HasIndex(u => u.Cpf).IsUnique();
    }
}
