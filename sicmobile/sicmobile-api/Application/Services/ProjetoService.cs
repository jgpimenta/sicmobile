using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class ProjetoService(SicMobileDbContext db)
{
    /// Admin e Gestao veem todos os projetos em aberto. Os demais, só os que têm checklist atribuído a eles.
    public async Task<List<Projeto>> ListarParaUsuarioAsync(Guid usuarioId, CancellationToken ct)
    {
        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == usuarioId, ct)
                      ?? throw new UnauthorizedAccessException("Usuário não encontrado.");

        var query = db.Projetos.AsNoTracking()
            .Where(p => p.Ativo && p.Status != StatusProjeto.Concluido && p.Status != StatusProjeto.Cancelado);

        if (usuario.Perfil is not (PerfilUsuario.Admin or PerfilUsuario.Gestao))
            query = query.Where(p => p.Checklists.Any(c => c.Ativo && c.Executores.Any(e => e.UsuarioId == usuarioId)));

        return await query.OrderBy(p => p.NumeroSicmobile).ToListAsync(ct);
    }

    public async Task<Projeto> CriarAsync(Projeto projeto, CancellationToken ct)
    {
        db.Projetos.Add(projeto);
        await db.SaveChangesAsync(ct);
        return projeto;
    }
}
