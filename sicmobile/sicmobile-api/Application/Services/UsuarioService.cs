using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class UsuarioService(SicMobileDbContext db)
{
    /// Usuários ativos, para escolher os executores do checklist. Busca opcional por nome ou e-mail.
    public async Task<List<UsuarioResumoDto>> ListarAtivosAsync(string? busca, CancellationToken ct)
    {
        var query = db.Usuarios.AsNoTracking().Where(u => u.Ativo);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(u => u.Nome.Contains(termo) || u.Email.Contains(termo));
        }

        return await query.OrderBy(u => u.Nome)
            .Select(u => new UsuarioResumoDto(u.Id, u.Nome, u.Email, u.Perfil))
            .ToListAsync(ct);
    }
}
