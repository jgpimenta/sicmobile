using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Common.Exceptions;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Auth;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

/// Execução (pelos executores) e validação (pelo criador) de cada tarefa do checklist.
/// Pendente -> Concluida -> Validada; se o criador reprovar, volta de Concluida para Pendente.
public class TarefaService(SicMobileDbContext db, IAccessScopeProvider escopo, ArmazenamentoFotos fotos, MarcaDaguaService marcaDagua)
{
    /// Recebe a foto, estampa a marca d'água e conclui a tarefa. Vale a primeira que chegar: se dois executores enviarem
    /// ao mesmo tempo, a versão do item (rowversion) faz a segunda gravação falhar com 409.
    public async Task<ItemChecklistDto> EnviarFotoAsync(Guid checklistId, Guid itemId, EnviarFotoDto dto, CancellationToken ct)
    {
        var clientId = dto.ClientId!.Value;
        var item = await ObterParaExecutarAsync(checklistId, itemId, ct);
        if (await JaRegistradaAsync(clientId, itemId, ct)) return item.ParaDto();
        ExigirPendente(item);

        using var memoria = new MemoryStream();
        await dto.Arquivo!.CopyToAsync(memoria, ct);
        var original = memoria.ToArray();
        if (!ArmazenamentoFotos.EhJpegOuPng(original))
            throw new ValidacaoException("Envie a foto em JPEG ou PNG.");

        var usuarioId = escopo.UsuarioId;
        var cpf = await db.Usuarios.Where(u => u.Id == usuarioId).Select(u => u.Cpf).FirstAsync(ct);
        var codigo = await db.Checklists.Where(c => c.Id == checklistId).Select(c => c.Codigo).FirstAsync(ct);

        var agora = DateTime.UtcNow;   // a hora da foto é a do servidor, não a do celular
        // Só a versão estampada é guardada, e o hash é dela: é o arquivo que serve de evidência.
        var conteudo = marcaDagua.Estampar(original,
            new DadosMarcaDagua(dto.Latitude!.Value, dto.Longitude!.Value, agora, cpf, codigo));

        var foto = new FotoEvidencia
        {
            ClientId = clientId,
            Latitude = dto.Latitude!.Value,
            Longitude = dto.Longitude!.Value,
            DtHoraUtc = agora,
            HashSha256 = Convert.ToHexStringLower(SHA256.HashData(conteudo))
        };
        foto.CaminhoArquivo = $"{checklistId}/{foto.Id}.jpg";

        var execucao = NovaExecucao(itemId, clientId, ResultadoExecucao.FotoEnviada, agora);
        execucao.Observacao = dto.Observacao?.Trim();
        execucao.Fotos.Add(foto);

        await fotos.SalvarAsync(foto.CaminhoArquivo, conteudo, ct);
        try
        {
            return await ConcluirAsync(item, execucao, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            fotos.Remover(foto.CaminhoArquivo);   // outra execução chegou antes: esta foto não foi registrada
            throw;
        }
    }

    public async Task<ItemChecklistDto> RegistrarNaoExecutadaAsync(Guid checklistId, Guid itemId, NaoFoiPossivelExecutarDto dto, CancellationToken ct)
    {
        var clientId = dto.ClientId!.Value;
        var item = await ObterParaExecutarAsync(checklistId, itemId, ct);
        if (await JaRegistradaAsync(clientId, itemId, ct)) return item.ParaDto();
        ExigirPendente(item);

        var execucao = NovaExecucao(itemId, clientId, ResultadoExecucao.NaoFoiPossivelExecutar, DateTime.UtcNow);
        execucao.Justificativa = dto.Justificativa.Trim();
        return await ConcluirAsync(item, execucao, ct);
    }

    public async Task<ItemChecklistDto> ValidarAsync(Guid checklistId, Guid itemId, CancellationToken ct)
    {
        var item = await ObterParaValidarAsync(checklistId, itemId, ct);

        item.Situacao = SituacaoItem.Validada;
        item.DtValidacaoUtc = DateTime.UtcNow;
        item.DtAtualizacao = item.DtValidacaoUtc;
        await db.SaveChangesAsync(ct);
        return item.ParaDto();
    }

    /// A tarefa volta a pendente, com o motivo. A execução reprovada e sua foto ficam no banco como histórico.
    public async Task<ItemChecklistDto> ReprovarAsync(Guid checklistId, Guid itemId, ReprovarTarefaDto dto, CancellationToken ct)
    {
        var item = await ObterParaValidarAsync(checklistId, itemId, ct);
        var agora = DateTime.UtcNow;
        var motivo = dto.Motivo.Trim();

        foreach (var execucao in item.Respostas)
        {
            execucao.Ativo = false;
            execucao.MotivoReprovacao = motivo;
            execucao.DtAtualizacao = agora;
        }

        item.Situacao = SituacaoItem.Pendente;
        item.MotivoReprovacao = motivo;
        item.DtAtualizacao = agora;
        await db.SaveChangesAsync(ct);
        return item.ParaDto();
    }

    public async Task<(Stream Conteudo, string Tipo)> AbrirFotoAsync(Guid checklistId, Guid itemId, Guid fotoId, CancellationToken ct)
    {
        await ObterChecklistAsync(checklistId, ct);

        var caminho = await db.RespostasVistoria
            .Where(r => r.ItemChecklistId == itemId && r.ItemChecklist.ChecklistId == checklistId)
            .SelectMany(r => r.Fotos)
            .Where(f => f.Id == fotoId && f.Ativo)
            .Select(f => f.CaminhoArquivo).FirstOrDefaultAsync(ct);

        var conteudo = caminho is null ? null : fotos.Abrir(caminho);
        return conteudo is null
            ? throw new NaoEncontradoException("Foto não encontrada.")
            : (conteudo, caminho!.EndsWith(".png") ? "image/png" : "image/jpeg");
    }

    private async Task<ItemChecklistDto> ConcluirAsync(ItemChecklist item, RespostaVistoria execucao, CancellationToken ct)
    {
        item.Situacao = SituacaoItem.Concluida;
        item.MotivoReprovacao = null;
        item.DtAtualizacao = execucao.DtRespostaUtc;
        db.RespostasVistoria.Add(execucao);   // Add explícito: a chave Guid já vem preenchida
        await db.SaveChangesAsync(ct);

        await db.Entry(execucao).Reference(r => r.Usuario).LoadAsync(ct);
        return item.ParaDto();
    }

    private RespostaVistoria NovaExecucao(Guid itemId, Guid clientId, ResultadoExecucao resultado, DateTime agora) => new()
    {
        ItemChecklistId = itemId,
        UsuarioId = escopo.UsuarioId,
        ClientId = clientId,
        Resultado = resultado,
        DtRespostaUtc = agora
    };

    /// Reenvio do app (mesmo ClientId): devolve a situação atual em vez de executar de novo.
    private async Task<bool> JaRegistradaAsync(Guid clientId, Guid itemId, CancellationToken ct)
    {
        var existente = await db.RespostasVistoria.AsNoTracking().FirstOrDefaultAsync(r => r.ClientId == clientId, ct);
        if (existente is null) return false;
        if (existente.ItemChecklistId != itemId || existente.UsuarioId != escopo.UsuarioId)
            throw new RegraNegocioException("ClientId já usado em outra execução.");
        return true;
    }

    private static void ExigirPendente(ItemChecklist item)
    {
        if (item.Situacao != SituacaoItem.Pendente)
            throw new TransicaoStatusInvalidaException("Esta tarefa já foi concluída.");
    }

    private async Task<ItemChecklist> ObterParaExecutarAsync(Guid checklistId, Guid itemId, CancellationToken ct)
    {
        await ObterChecklistAsync(checklistId, ct);

        var usuarioId = escopo.UsuarioId;
        if (!await db.ChecklistExecutores.AnyAsync(e => e.ChecklistId == checklistId && e.UsuarioId == usuarioId, ct))
            throw new SemPermissaoException("Só os executores designados podem executar as tarefas deste checklist.");

        return await ObterItemAsync(checklistId, itemId, ct);
    }

    private async Task<ItemChecklist> ObterParaValidarAsync(Guid checklistId, Guid itemId, CancellationToken ct)
    {
        var checklist = await ObterChecklistAsync(checklistId, ct);
        if (checklist.CriadoPorId != escopo.UsuarioId)
            throw new SemPermissaoException("Só quem criou o checklist pode validar as tarefas.");

        var item = await ObterItemAsync(checklistId, itemId, ct);
        if (item.Situacao != SituacaoItem.Concluida)
            throw new TransicaoStatusInvalidaException(item.Situacao == SituacaoItem.Pendente
                ? "Esta tarefa ainda não foi concluída pelo executor."
                : "Esta tarefa já foi validada.");
        return item;
    }

    private async Task<Checklist> ObterChecklistAsync(Guid id, CancellationToken ct)
        => await db.Checklists.AsNoTracking().VisiveisPara(escopo).FirstOrDefaultAsync(c => c.Id == id, ct)
           ?? throw new NaoEncontradoException("Checklist não encontrado.");

    private async Task<ItemChecklist> ObterItemAsync(Guid checklistId, Guid itemId, CancellationToken ct)
        => await db.ItensChecklist.ComExecucaoAtual()
               .FirstOrDefaultAsync(i => i.Id == itemId && i.ChecklistId == checklistId && i.Ativo, ct)
           ?? throw new NaoEncontradoException("Item do checklist não encontrado.");
}
