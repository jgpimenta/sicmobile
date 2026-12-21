using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Common.Exceptions;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Infrastructure.Auth;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class ChecklistService(SicMobileDbContext db, IAccessScopeProvider escopo)
{
    public async Task<List<ChecklistResumoDto>> ListarPorProjetoAsync(Guid projetoId, CancellationToken ct)
    {
        await GarantirAcessoProjetoAsync(projetoId, ct);

        return await db.Checklists.AsNoTracking()
            .Where(c => c.ProjetoId == projetoId && c.Ativo)
            .OrderByDescending(c => c.DtGeracao)
            .Select(c => new ChecklistResumoDto(c.Id, c.ProjetoId, c.Codigo, c.DtGeracao, c.Itens.Count(i => i.Ativo)))
            .ToListAsync(ct);
    }

    public async Task<ChecklistDto> ObterAsync(Guid id, CancellationToken ct)
    {
        var checklist = await db.Checklists.AsNoTracking()
            .Include(c => c.Itens.Where(i => i.Ativo))
            .FirstOrDefaultAsync(c => c.Id == id && c.Ativo, ct)
            ?? throw new NaoEncontradoException("Checklist não encontrado.");

        await GarantirAcessoProjetoAsync(checklist.ProjetoId, ct);
        return ParaDto(checklist);
    }

    public async Task<ChecklistDto> CriarAsync(CriarChecklistDto dto, CancellationToken ct)
    {
        await GarantirAcessoProjetoAsync(dto.ProjetoId, ct);

        var codigo = dto.Codigo.Trim();
        if (await db.Checklists.AnyAsync(c => c.ProjetoId == dto.ProjetoId && c.Codigo == codigo && c.Ativo, ct))
            throw new RegraNegocioException($"Já existe um checklist com o código {codigo} neste projeto.");

        var checklist = new Checklist { ProjetoId = dto.ProjetoId, Codigo = codigo };
        var ordem = 1;
        foreach (var item in dto.Itens ?? [])
            checklist.Itens.Add(NovoItem(item, ordem++));

        db.Checklists.Add(checklist);
        await db.SaveChangesAsync(ct);
        return ParaDto(checklist);
    }

    public async Task<ItemChecklistDto> AdicionarItemAsync(Guid checklistId, ItemChecklistEntradaDto dto, CancellationToken ct)
    {
        var checklist = await ObterChecklistEditavelAsync(checklistId, ct);
        var proximaOrdem = await db.ItensChecklist
            .Where(i => i.ChecklistId == checklistId && i.Ativo)
            .Select(i => (int?)i.Ordem).MaxAsync(ct) ?? 0;

        var item = NovoItem(dto, proximaOrdem + 1);
        item.ChecklistId = checklist.Id;
        db.ItensChecklist.Add(item);
        await db.SaveChangesAsync(ct);
        return ParaDto(item);
    }

    public async Task<ItemChecklistDto> AtualizarItemAsync(Guid checklistId, Guid itemId, ItemChecklistEntradaDto dto, CancellationToken ct)
    {
        await ObterChecklistEditavelAsync(checklistId, ct);
        var item = await db.ItensChecklist.FirstOrDefaultAsync(i => i.Id == itemId && i.ChecklistId == checklistId && i.Ativo, ct)
                   ?? throw new NaoEncontradoException("Item do checklist não encontrado.");

        item.Grupo = dto.Grupo;
        item.Pergunta = dto.Pergunta.Trim();
        if (dto.Ordem is int ordem) item.Ordem = ordem;
        item.DtAtualizacao = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return ParaDto(item);
    }

    /// Exclusão lógica (Ativo = false): o item some do checklist, mas o histórico fica no banco.
    public async Task RemoverItemAsync(Guid checklistId, Guid itemId, CancellationToken ct)
    {
        await ObterChecklistEditavelAsync(checklistId, ct);
        var item = await db.ItensChecklist.FirstOrDefaultAsync(i => i.Id == itemId && i.ChecklistId == checklistId && i.Ativo, ct)
                   ?? throw new NaoEncontradoException("Item do checklist não encontrado.");

        item.Ativo = false;
        item.DtAtualizacao = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    /// Depois que uma vistoria usa o checklist, ele não pode mais mudar: as respostas apontam para os itens.
    private async Task<Checklist> ObterChecklistEditavelAsync(Guid checklistId, CancellationToken ct)
    {
        var checklist = await db.Checklists.FirstOrDefaultAsync(c => c.Id == checklistId && c.Ativo, ct)
                        ?? throw new NaoEncontradoException("Checklist não encontrado.");
        await GarantirAcessoProjetoAsync(checklist.ProjetoId, ct);

        if (await db.Vistorias.AnyAsync(v => v.ChecklistId == checklistId, ct))
            throw new RegraNegocioException("Este checklist já foi usado em vistoria e não pode ser alterado. Crie um novo checklist.");

        return checklist;
    }

    private async Task GarantirAcessoProjetoAsync(Guid projetoId, CancellationToken ct)
    {
        var entidadeId = await db.Projetos.Where(p => p.Id == projetoId && p.Ativo)
                             .Select(p => (Guid?)p.EntidadeId).FirstOrDefaultAsync(ct)
                         ?? throw new NaoEncontradoException("Projeto não encontrado.");

        if (!escopo.PodeAcessarEntidade(entidadeId))
            throw new SemPermissaoException();
    }

    private static ItemChecklist NovoItem(ItemChecklistEntradaDto dto, int ordemPadrao) => new()
    {
        Grupo = dto.Grupo,
        Pergunta = dto.Pergunta.Trim(),
        Ordem = dto.Ordem ?? ordemPadrao
    };

    private static ItemChecklistDto ParaDto(ItemChecklist i) => new(i.Id, i.Grupo, i.Pergunta, i.Ordem, i.EhCritico);

    private static ChecklistDto ParaDto(Checklist c) => new(
        c.Id, c.ProjetoId, c.Codigo, c.DtGeracao,
        c.Itens.Where(i => i.Ativo).OrderBy(i => i.Ordem).Select(ParaDto).ToList());
}
