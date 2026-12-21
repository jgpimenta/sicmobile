using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Common.Exceptions;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Auth;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class VistoriaService(SicMobileDbContext db, IAccessScopeProvider escopo)
{
    public async Task<List<VistoriaResumoDto>> ListarPorProjetoAsync(Guid projetoId, CancellationToken ct)
    {
        await GarantirAcessoProjetoAsync(projetoId, ct);

        return await db.Vistorias.AsNoTracking()
            .Where(v => v.ProjetoId == projetoId && v.Ativo)
            .OrderByDescending(v => v.DtInicioUtc)
            .Select(v => new VistoriaResumoDto(v.Id, v.ClientId, v.ProjetoId, v.InstalacaoId, v.ChecklistId,
                v.VistoriadorId, v.Vistoriador.Nome, v.Status, v.DtInicioUtc, v.DtConclusaoUtc))
            .ToListAsync(ct);
    }

    public async Task<VistoriaDto> ObterAsync(Guid id, CancellationToken ct)
    {
        var vistoria = await CarregarAsync(id, ct, rastrear: false);
        await GarantirAcessoProjetoAsync(vistoria.ProjetoId, ct);
        return ParaDto(vistoria);
    }

    /// Cria a vistoria em andamento. Se o app reenviar o mesmo ClientId, devolve a já existente.
    public async Task<(VistoriaDto Vistoria, bool Criada)> IniciarAsync(IniciarVistoriaDto dto, CancellationToken ct)
    {
        var existente = await db.Vistorias.AsNoTracking().FirstOrDefaultAsync(v => v.ClientId == dto.ClientId, ct);
        if (existente is not null)
        {
            if (existente.VistoriadorId != escopo.UsuarioId)
                throw new RegraNegocioException("ClientId já usado por outra vistoria.");
            return (await ObterAsync(existente.Id, ct), false);
        }

        await GarantirAcessoProjetoAsync(dto.ProjetoId, ct);

        if (!await db.Checklists.AnyAsync(c => c.Id == dto.ChecklistId && c.ProjetoId == dto.ProjetoId && c.Ativo, ct))
            throw new ValidacaoException("Checklist não encontrado neste projeto.");

        if (!await db.ItensChecklist.AnyAsync(i => i.ChecklistId == dto.ChecklistId && i.Ativo, ct))
            throw new RegraNegocioException("O checklist não tem itens.");

        if (dto.InstalacaoId is Guid instalacaoId
            && !await db.Instalacoes.AnyAsync(i => i.Id == instalacaoId && i.ProjetoId == dto.ProjetoId && i.Ativo, ct))
            throw new ValidacaoException("Instalação não encontrada neste projeto.");

        var vistoria = new Vistoria
        {
            ClientId = dto.ClientId,
            ProjetoId = dto.ProjetoId,
            ChecklistId = dto.ChecklistId,
            InstalacaoId = dto.InstalacaoId,
            VistoriadorId = escopo.UsuarioId,
            Observacao = dto.Observacao?.Trim(),
            Status = StatusVistoria.EmAndamento,
            DtInicioUtc = DateTime.UtcNow
        };

        db.Vistorias.Add(vistoria);
        await db.SaveChangesAsync(ct);
        return (await ObterAsync(vistoria.Id, ct), true);
    }

    /// Grava ou atualiza respostas. A mesma resposta (ClientId, ou o mesmo item na mesma vistoria)
    /// é atualizada em vez de duplicada, então o app pode reenviar sem medo.
    public async Task<VistoriaDto> SalvarRespostasAsync(Guid vistoriaId, SalvarRespostasDto dto, CancellationToken ct)
    {
        var vistoria = await ObterEmAndamentoDoVistoriadorAsync(vistoriaId, ct);

        var itensValidos = await db.ItensChecklist
            .Where(i => i.ChecklistId == vistoria.ChecklistId && i.Ativo)
            .Select(i => i.Id).ToListAsync(ct);

        if (dto.Respostas.Select(r => r.ItemChecklistId).Distinct().Count() != dto.Respostas.Count)
            throw new ValidacaoException("Há mais de uma resposta para o mesmo item no envio.");

        var invalidos = dto.Respostas.Where(r => !itensValidos.Contains(r.ItemChecklistId)).ToList();
        if (invalidos.Count > 0)
            throw new ValidacaoException("Há respostas para itens que não pertencem ao checklist desta vistoria.");

        var clientIds = dto.Respostas.Select(r => r.ClientId).ToList();
        if (await db.RespostasVistoria.AnyAsync(r => clientIds.Contains(r.ClientId) && r.VistoriaId != vistoriaId, ct))
            throw new RegraNegocioException("ClientId de resposta já usado em outra vistoria.");

        var agora = DateTime.UtcNow;
        foreach (var entrada in dto.Respostas)
        {
            var resposta = vistoria.Respostas.FirstOrDefault(r => r.ClientId == entrada.ClientId)
                        ?? vistoria.Respostas.FirstOrDefault(r => r.ItemChecklistId == entrada.ItemChecklistId);

            if (resposta is null)
            {
                resposta = new RespostaVistoria
                {
                    VistoriaId = vistoria.Id,
                    ItemChecklistId = entrada.ItemChecklistId,
                    ClientId = entrada.ClientId
                };
                db.RespostasVistoria.Add(resposta);   // Add explícito: a chave Guid já vem preenchida
                vistoria.Respostas.Add(resposta);
            }
            else
            {
                resposta.DtAtualizacao = agora;
            }

            resposta.UsuarioId = escopo.UsuarioId;
            resposta.Valor = entrada.Valor;
            resposta.Constatacao = entrada.Constatacao?.Trim();
            resposta.Observacao = entrada.Observacao?.Trim();
            resposta.DtRespostaUtc = entrada.DtRespostaUtc?.ToUniversalTime() ?? agora;
        }

        vistoria.DtAtualizacao = agora;
        await db.SaveChangesAsync(ct);
        return ParaDto(vistoria);
    }

    /// Conclui a vistoria. Todos os itens críticos precisam estar respondidos (Sim, Não ou Não se aplica).
    public async Task<VistoriaDto> ConcluirAsync(Guid vistoriaId, FinalizarVistoriaDto dto, CancellationToken ct)
    {
        var vistoria = await ObterEmAndamentoDoVistoriadorAsync(vistoriaId, ct);

        var criticos = await db.ItensChecklist
            .Where(i => i.ChecklistId == vistoria.ChecklistId && i.Ativo && i.Grupo == GrupoItemChecklist.Critico)
            .Select(i => i.Id).ToListAsync(ct);

        var respondidos = vistoria.Respostas
            .Where(r => r.Ativo && r.Valor != ValorResposta.NaoRespondido)
            .Select(r => r.ItemChecklistId).ToHashSet();

        var faltando = criticos.Count(id => !respondidos.Contains(id));
        if (faltando > 0)
            throw new RegraNegocioException($"Faltam {faltando} item(ns) crítico(s) sem resposta.");

        vistoria.Status = StatusVistoria.Concluida;
        vistoria.DtConclusaoUtc = DateTime.UtcNow;
        vistoria.DtAtualizacao = vistoria.DtConclusaoUtc;
        if (!string.IsNullOrWhiteSpace(dto.Observacao)) vistoria.Observacao = dto.Observacao.Trim();

        await db.SaveChangesAsync(ct);
        return ParaDto(vistoria);
    }

    /// Cancela uma vistoria em andamento. Pode ser feito pelo próprio vistoriador ou por Admin/Gestão.
    public async Task<VistoriaDto> CancelarAsync(Guid vistoriaId, FinalizarVistoriaDto dto, CancellationToken ct)
    {
        var vistoria = await CarregarAsync(vistoriaId, ct, rastrear: true);
        await GarantirAcessoProjetoAsync(vistoria.ProjetoId, ct);

        var ehGestao = escopo.Perfil is PerfilUsuario.Admin or PerfilUsuario.Gestao;
        if (vistoria.VistoriadorId != escopo.UsuarioId && !ehGestao)
            throw new SemPermissaoException("Só o vistoriador ou a gestão podem cancelar esta vistoria.");

        if (vistoria.Status != StatusVistoria.EmAndamento)
            throw new TransicaoStatusInvalidaException($"A vistoria está {vistoria.Status} e não pode ser cancelada.");

        vistoria.Status = StatusVistoria.Cancelada;
        vistoria.DtConclusaoUtc = DateTime.UtcNow;
        vistoria.DtAtualizacao = vistoria.DtConclusaoUtc;
        if (!string.IsNullOrWhiteSpace(dto.Observacao)) vistoria.Observacao = dto.Observacao.Trim();

        await db.SaveChangesAsync(ct);
        return ParaDto(vistoria);
    }

    private async Task<Vistoria> ObterEmAndamentoDoVistoriadorAsync(Guid vistoriaId, CancellationToken ct)
    {
        var vistoria = await CarregarAsync(vistoriaId, ct, rastrear: true);
        await GarantirAcessoProjetoAsync(vistoria.ProjetoId, ct);

        if (vistoria.VistoriadorId != escopo.UsuarioId)
            throw new SemPermissaoException("Só o vistoriador que iniciou a vistoria pode alterá-la.");

        if (vistoria.Status != StatusVistoria.EmAndamento)
            throw new TransicaoStatusInvalidaException($"A vistoria está {vistoria.Status} e não pode mais ser alterada.");

        return vistoria;
    }

    private async Task<Vistoria> CarregarAsync(Guid id, CancellationToken ct, bool rastrear)
    {
        IQueryable<Vistoria> query = db.Vistorias
            .Include(v => v.Vistoriador)
            .Include(v => v.Respostas).ThenInclude(r => r.Fotos);
        if (!rastrear) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(v => v.Id == id && v.Ativo, ct)
               ?? throw new NaoEncontradoException("Vistoria não encontrada.");
    }

    private async Task GarantirAcessoProjetoAsync(Guid projetoId, CancellationToken ct)
    {
        var entidadeId = await db.Projetos.Where(p => p.Id == projetoId && p.Ativo)
                             .Select(p => (Guid?)p.EntidadeId).FirstOrDefaultAsync(ct)
                         ?? throw new NaoEncontradoException("Projeto não encontrado.");

        if (!escopo.PodeAcessarEntidade(entidadeId))
            throw new SemPermissaoException();
    }

    private static VistoriaDto ParaDto(Vistoria v) => new(
        v.Id, v.ClientId, v.ProjetoId, v.InstalacaoId, v.ChecklistId,
        v.VistoriadorId, v.Vistoriador.Nome, v.Status, v.DtInicioUtc, v.DtConclusaoUtc, v.Observacao,
        v.Respostas.Where(r => r.Ativo)
            .Select(r => new RespostaDto(r.Id, r.ClientId, r.ItemChecklistId, r.Valor,
                r.Constatacao, r.Observacao, r.DtRespostaUtc, r.Fotos.Count(f => f.Ativo)))
            .ToList());
}
