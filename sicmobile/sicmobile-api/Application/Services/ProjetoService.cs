using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class ProjetoService(SicMobileDbContext db)
{
    public async Task<List<Projeto>> ListarParaUsuarioAsync(Guid usuarioId, CancellationToken ct)
    {
        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == usuarioId, ct)
                      ?? throw new UnauthorizedAccessException("Usuário não encontrado.");

        var query = db.Projetos.AsNoTracking().Where(p => p.Status == StatusProjeto.Ativo || p.Status == StatusProjeto.EmVistoria);

        if (usuario.Perfil == PerfilUsuario.Usuario)
        {
            var entidadesDoUsuario = db.VinculosEntidadeUsuario
                .Where(v => v.UsuarioId == usuarioId && v.Ativo)
                .Select(v => v.EntidadeId);

            query = query.Where(p => entidadesDoUsuario.Contains(p.EntidadeId));
        }

        return await query.OrderBy(p => p.NumeroProcesso).ToListAsync(ct);
    }

    public async Task<Projeto> CriarAsync(Projeto projeto, CancellationToken ct)
    {
        if (!await db.Entidades.AnyAsync(e => e.Id == projeto.EntidadeId && e.Ativo, ct))
            throw new ArgumentException($"Entidade {projeto.EntidadeId} não encontrada.");

        db.Projetos.Add(projeto);
        await db.SaveChangesAsync(ct);
        return projeto;
    }
}
