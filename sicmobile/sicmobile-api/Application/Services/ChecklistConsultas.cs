using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Application.Services;

/// Regra de visibilidade e montagem dos DTOs, usadas por ChecklistService e TarefaService.
public static class ChecklistConsultas
{
    /// Admin e Gestao veem todos os checklists. Os demais, só aqueles em que são executores.
    public static IQueryable<Checklist> VisiveisPara(this IQueryable<Checklist> query, IAccessScopeProvider escopo)
    {
        query = query.Where(c => c.Ativo && c.Projeto.Ativo);
        if (escopo.Perfil is PerfilUsuario.Admin or PerfilUsuario.Gestao)
            return query;

        var usuarioId = escopo.UsuarioId;
        return query.Where(c => c.Executores.Any(e => e.UsuarioId == usuarioId));
    }

    public static IQueryable<ChecklistResumoDto> ParaResumo(this IQueryable<Checklist> query, Guid usuarioId) =>
        query.Select(c => new ChecklistResumoDto(
            c.Id, c.ProjetoId, c.Projeto.NumeroSicmobile, c.Projeto.Objeto, c.Codigo, c.Nome, c.DataEntrega,
            c.Situacao, c.CriadoPorId, c.CriadoPor != null ? c.CriadoPor.Nome : null, c.CriadoPorId == usuarioId,
            c.DtGeracao,
            c.Itens.Count(i => i.Ativo),
            c.Itens.Count(i => i.Ativo && i.Situacao != SituacaoItem.Pendente),
            c.Itens.Count(i => i.Ativo && i.Situacao == SituacaoItem.Validada)));

    /// Itens com a execução atual. Execuções reprovadas e respostas anteriores à v4.0 ficam de fora.
    public static IQueryable<ItemChecklist> ComExecucaoAtual(this IQueryable<ItemChecklist> query) =>
        query
            .Include(i => i.Respostas.Where(r => r.Ativo && r.VistoriaId == null)).ThenInclude(r => r.Usuario)
            .Include(i => i.Respostas.Where(r => r.Ativo && r.VistoriaId == null)).ThenInclude(r => r.Fotos);

    public static ItemChecklistDto ParaDto(this ItemChecklist i)
    {
        var execucao = i.Respostas.FirstOrDefault(r => r.Ativo && r.VistoriaId == null);
        return new ItemChecklistDto(
            i.Id, i.Grupo, i.Pergunta, i.Ordem, i.EhCritico, i.Situacao, i.DtValidacaoUtc, i.MotivoReprovacao,
            execucao is null ? null : new ExecucaoDto(
                execucao.Id, execucao.ClientId, execucao.Resultado, execucao.Justificativa, execucao.Observacao,
                execucao.UsuarioId, execucao.Usuario.Nome, execucao.DtRespostaUtc,
                execucao.Fotos.Where(f => f.Ativo)
                    .Select(f => new FotoDto(f.Id, f.Latitude, f.Longitude, f.DtHoraUtc, f.HashSha256)).ToList()));
    }
}
