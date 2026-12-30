using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Common;
using SicMobile.Api.Common.Exceptions;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Auth;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class ChecklistService(SicMobileDbContext db, IAccessScopeProvider escopo)
{
    /// Todos os checklists visíveis ao usuário, ou só os de um projeto. Os já finalizados ficam por último.
    public async Task<List<ChecklistResumoDto>> ListarAsync(Guid? projetoId, CancellationToken ct)
        => await db.Checklists.AsNoTracking()
            .VisiveisPara(escopo)
            .Where(c => projetoId == null || c.ProjetoId == projetoId)
            .OrderBy(c => c.Situacao).ThenBy(c => c.DataEntrega)
            .ParaResumo(escopo.UsuarioId)
            .ToListAsync(ct);

    /// Checklists em andamento atribuídos ao usuário logado, pelo prazo mais próximo.
    public async Task<List<ChecklistResumoDto>> ListarAtribuidosAsync(CancellationToken ct)
    {
        var usuarioId = escopo.UsuarioId;
        return await db.Checklists.AsNoTracking()
            .VisiveisPara(escopo)
            .Where(c => c.Situacao == SituacaoChecklist.EmAndamento && c.Executores.Any(e => e.UsuarioId == usuarioId))
            .OrderBy(c => c.DataEntrega)
            .ParaResumo(usuarioId)
            .ToListAsync(ct);
    }

    public async Task<ChecklistDto> ObterAsync(Guid id, CancellationToken ct)
    {
        var checklist = await db.Checklists.AsNoTracking()
            .VisiveisPara(escopo)
            .Include(c => c.Projeto)
            .Include(c => c.CriadoPor)
            .Include(c => c.Executores).ThenInclude(e => e.Usuario)
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NaoEncontradoException("Checklist não encontrado.");

        var itens = await db.ItensChecklist.AsNoTracking()
            .Where(i => i.ChecklistId == id && i.Ativo)
            .OrderBy(i => i.Ordem)
            .ComExecucaoAtual()
            .ToListAsync(ct);

        return new ChecklistDto(
            checklist.Id, checklist.ProjetoId, checklist.Projeto.Objeto, checklist.Codigo, checklist.Nome,
            checklist.DataEntrega, checklist.Situacao, checklist.CriadoPorId, checklist.CriadoPor?.Nome,
            checklist.CriadoPorId == escopo.UsuarioId,
            checklist.Situacao != SituacaoChecklist.Validado && TemPermissaoParaEditar(checklist),
            checklist.DtGeracao, checklist.DtValidacaoFinalUtc, checklist.Versao,
            checklist.Executores.Select(e => new ExecutorDto(e.UsuarioId, e.Usuario.Nome)).OrderBy(e => e.Nome).ToList(),
            itens.Select(i => i.ParaDto()).ToList());
    }

    public async Task<ChecklistDto> CriarAsync(CriarChecklistDto dto, CancellationToken ct)
    {
        var projeto = await db.Projetos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == dto.ProjetoId && p.Ativo, ct)
                      ?? throw new NaoEncontradoException("Projeto não encontrado.");

        ValidarPrazo(dto.DataEntrega);
        var executores = dto.ExecutoresIds.Distinct().ToList();
        await ValidarExecutoresAsync(executores, ct);

        var checklist = new Checklist
        {
            ProjetoId = projeto.Id,
            Codigo = await DefinirCodigoAsync(projeto, dto.Codigo, ct),
            Nome = dto.Nome.Trim(),
            DataEntrega = dto.DataEntrega,
            CriadoPorId = escopo.UsuarioId
        };

        var ordem = 1;
        foreach (var item in dto.Itens)
            checklist.Itens.Add(NovoItem(item, ordem++));
        foreach (var usuarioId in executores)
            checklist.Executores.Add(new ChecklistExecutor { UsuarioId = usuarioId });

        db.Checklists.Add(checklist);
        await db.SaveChangesAsync(ct);
        return await ObterAsync(checklist.Id, ct);
    }

    /// Altera nome, prazo, executores e itens, tudo de uma vez, enquanto a finalização não foi validada.
    public async Task<ChecklistDto> AtualizarAsync(Guid id, AtualizarChecklistDto dto, CancellationToken ct)
    {
        var checklist = await ObterParaEditarAsync(id, ct);
        if (!checklist.Versao.SequenceEqual(dto.Versao))
            throw new ConflitoException("Este checklist foi alterado por outra pessoa depois que você abriu a tela. Recarregue para ver a versão atual.");

        await db.Entry(checklist).Collection(c => c.Executores).LoadAsync(ct);

        if (dto.DataEntrega != checklist.DataEntrega) ValidarPrazo(dto.DataEntrega);

        var desejados = dto.ExecutoresIds.Distinct().ToList();
        var novos = desejados.Except(checklist.Executores.Select(e => e.UsuarioId)).ToList();
        await ValidarExecutoresAsync(novos, ct);

        db.ChecklistExecutores.RemoveRange(checklist.Executores.Where(e => !desejados.Contains(e.UsuarioId)));
        db.ChecklistExecutores.AddRange(novos.Select(u => new ChecklistExecutor { ChecklistId = id, UsuarioId = u }));

        await AtualizarItensAsync(id, dto.Itens, ct);

        checklist.Nome = dto.Nome.Trim();
        checklist.DataEntrega = dto.DataEntrega;
        // Checklists anteriores à v4.0 não têm criador: quem os completa passa a validar as tarefas.
        checklist.CriadoPorId ??= escopo.UsuarioId;

        await db.SaveChangesAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<ItemChecklistDto> AdicionarItemAsync(Guid checklistId, ItemChecklistEntradaDto dto, CancellationToken ct)
    {
        await ObterParaEditarAsync(checklistId, ct);
        var proximaOrdem = await db.ItensChecklist
            .Where(i => i.ChecklistId == checklistId && i.Ativo)
            .Select(i => (int?)i.Ordem).MaxAsync(ct) ?? 0;

        var item = NovoItem(dto, proximaOrdem + 1);
        item.ChecklistId = checklistId;
        db.ItensChecklist.Add(item);
        await db.SaveChangesAsync(ct);
        return item.ParaDto();
    }

    public async Task<ItemChecklistDto> AtualizarItemAsync(Guid checklistId, Guid itemId, ItemChecklistEntradaDto dto, CancellationToken ct)
    {
        await ObterParaEditarAsync(checklistId, ct);
        var item = await ObterItemNaoExecutadoAsync(checklistId, itemId, ct);

        item.Grupo = dto.Grupo;
        item.Pergunta = dto.Pergunta.Trim();
        if (dto.Ordem is int ordem) item.Ordem = ordem;
        item.DtAtualizacao = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return item.ParaDto();
    }

    /// Exclusão lógica (Ativo = false): o item some do checklist, mas o histórico fica no banco.
    public async Task RemoverItemAsync(Guid checklistId, Guid itemId, CancellationToken ct)
    {
        await ObterParaEditarAsync(checklistId, ct);
        var item = await ObterItemNaoExecutadoAsync(checklistId, itemId, ct);

        if (!await db.ItensChecklist.AnyAsync(i => i.ChecklistId == checklistId && i.Ativo && i.Id != itemId, ct))
            throw new RegraNegocioException("O checklist precisa ter pelo menos um item.");

        item.Ativo = false;
        item.DtAtualizacao = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    /// O criador valida a finalização quando todas as tarefas já foram validadas por ele.
    public async Task<ChecklistDto> ValidarFinalizacaoAsync(Guid id, CancellationToken ct)
    {
        var checklist = await ObterEmAndamentoAsync(id, ct);

        if (checklist.CriadoPorId != escopo.UsuarioId)
            throw new SemPermissaoException("Só quem criou o checklist pode validar a finalização.");

        var situacoes = await db.ItensChecklist
            .Where(i => i.ChecklistId == id && i.Ativo)
            .Select(i => i.Situacao).ToListAsync(ct);

        if (situacoes.Count == 0)
            throw new RegraNegocioException("O checklist não tem itens.");

        var faltando = situacoes.Count(s => s != SituacaoItem.Validada);
        if (faltando > 0)
            throw new RegraNegocioException($"Faltam {faltando} tarefa(s) para concluir ou validar.");

        checklist.Situacao = SituacaoChecklist.Validado;
        checklist.DtValidacaoFinalUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await ObterAsync(id, ct);
    }

    /// Só um Admin ou quem criou o checklist pode editá-lo. Os outros usuários de Gestao apenas consultam.
    private bool TemPermissaoParaEditar(Checklist checklist) =>
        escopo.Perfil == PerfilUsuario.Admin || checklist.CriadoPorId == escopo.UsuarioId;

    private async Task<Checklist> ObterParaEditarAsync(Guid id, CancellationToken ct)
    {
        var checklist = await ObterEmAndamentoAsync(id, ct);
        return TemPermissaoParaEditar(checklist)
            ? checklist
            : throw new SemPermissaoException("Só um Admin ou quem criou o checklist pode editá-lo.");
    }

    /// Marca DtAtualizacao em toda alteração: assim a versão (rowversion) do checklist muda e, por exemplo,
    /// incluir um item ao mesmo tempo em que a finalização é validada resulta em 409, não em dado inconsistente.
    private async Task<Checklist> ObterEmAndamentoAsync(Guid id, CancellationToken ct)
    {
        var checklist = await db.Checklists.VisiveisPara(escopo).FirstOrDefaultAsync(c => c.Id == id, ct)
                        ?? throw new NaoEncontradoException("Checklist não encontrado.");

        if (checklist.Situacao == SituacaoChecklist.Validado)
            throw new TransicaoStatusInvalidaException("A finalização deste checklist já foi validada.");

        checklist.DtAtualizacao = DateTime.UtcNow;
        return checklist;
    }

    /// Depois da primeira execução (mesmo reprovada), o item não muda: o histórico se refere ao texto original.
    private async Task<ItemChecklist> ObterItemNaoExecutadoAsync(Guid checklistId, Guid itemId, CancellationToken ct)
    {
        var item = await db.ItensChecklist.FirstOrDefaultAsync(i => i.Id == itemId && i.ChecklistId == checklistId && i.Ativo, ct)
                   ?? throw new NaoEncontradoException("Item do checklist não encontrado.");

        if (await db.RespostasVistoria.AnyAsync(r => r.ItemChecklistId == itemId, ct))
            throw new RegraNegocioException("Este item já foi executado e não pode ser alterado nem removido.");

        return item;
    }

    /// Aplica só as diferenças. Se uma foto chegar para um item que está sendo alterado ou removido, a versão
    /// (rowversion) do item faz a gravação falhar com 409.
    private async Task AtualizarItensAsync(Guid checklistId, List<ItemChecklistEdicaoDto> enviados, CancellationToken ct)
    {
        var atuais = await db.ItensChecklist.Where(i => i.ChecklistId == checklistId && i.Ativo).ToListAsync(ct);
        var executados = await db.RespostasVistoria
            .Where(r => r.ItemChecklist.ChecklistId == checklistId)
            .Select(r => r.ItemChecklistId).Distinct().ToListAsync(ct);

        var ids = enviados.Where(e => e.Id != null).Select(e => e.Id!.Value).ToList();
        if (ids.Distinct().Count() != ids.Count || ids.Except(atuais.Select(i => i.Id)).Any())
            throw new ValidacaoException("Há itens repetidos ou que não pertencem a este checklist.");

        foreach (var item in atuais)
        {
            var enviado = enviados.FirstOrDefault(e => e.Id == item.Id);
            if (enviado is not null && enviado.Grupo == item.Grupo && enviado.Pergunta.Trim() == item.Pergunta)
                continue;

            if (executados.Contains(item.Id))
                throw new RegraNegocioException($"O item \"{item.Pergunta}\" já foi executado e não pode ser alterado nem removido.");

            if (enviado is null)
            {
                item.Ativo = false;
            }
            else
            {
                item.Grupo = enviado.Grupo;
                item.Pergunta = enviado.Pergunta.Trim();
            }
            item.DtAtualizacao = DateTime.UtcNow;
        }

        var ordem = atuais.Select(i => i.Ordem).DefaultIfEmpty(0).Max();
        foreach (var novo in enviados.Where(e => e.Id is null))
            db.ItensChecklist.Add(new ItemChecklist
            {
                ChecklistId = checklistId, Grupo = novo.Grupo, Pergunta = novo.Pergunta.Trim(), Ordem = ++ordem
            });
    }

    private async Task ValidarExecutoresAsync(List<Guid> usuariosIds, CancellationToken ct)
    {
        var encontrados = await db.Usuarios.CountAsync(u => usuariosIds.Contains(u.Id) && u.Ativo, ct);
        if (encontrados != usuariosIds.Count)
            throw new ValidacaoException("Há executores não encontrados ou inativos na lista.");
    }

    private static void ValidarPrazo(DateOnly dataEntrega)
    {
        if (dataEntrega < HorarioBrasilia.Hoje)
            throw new ValidacaoException("Informe uma data de entrega igual ou posterior a hoje.");
    }

    private async Task<string> DefinirCodigoAsync(Projeto projeto, string? informado, CancellationToken ct)
    {
        var codigos = await db.Checklists.Where(c => c.ProjetoId == projeto.Id)
            .Select(c => new { c.Codigo, c.Ativo }).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(informado))
        {
            var codigo = informado.Trim();
            if (codigos.Any(c => c.Ativo && string.Equals(c.Codigo, codigo, StringComparison.OrdinalIgnoreCase)))
                throw new RegraNegocioException($"Já existe um checklist com o código {codigo} neste projeto.");
            return codigo;
        }

        for (var n = codigos.Count + 1; ; n++)
        {
            var gerado = $"{projeto.NumeroSicmobile:D6}-{n:D2}";
            if (codigos.All(c => c.Codigo != gerado)) return gerado;
        }
    }

    private static ItemChecklist NovoItem(ItemChecklistEntradaDto dto, int ordemPadrao) => new()
    {
        Grupo = dto.Grupo,
        Pergunta = dto.Pergunta.Trim(),
        Ordem = dto.Ordem ?? ordemPadrao
    };
}
