using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

/// Tarefas (itens) de um checklist. Os executores designados enviam a foto ou registram que não foi
/// possível executar; só o criador do checklist valida ou reprova. As regras ficam em TarefaService.
[ApiController]
[Route("api/checklist/{checklistId:guid}/itens/{itemId:guid}")]
[Authorize(Policy = Policies.Internos)]
public class TarefaController(TarefaService tarefas) : ControllerBase
{
    /// Envia a foto (multipart/form-data) e conclui a tarefa.
    [HttpPost("foto")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ItemChecklistDto>> EnviarFoto(Guid checklistId, Guid itemId, [FromForm] EnviarFotoDto dto, CancellationToken ct)
        => Ok(await tarefas.EnviarFotoAsync(checklistId, itemId, dto, ct));

    /// Registra "Não foi possível executar", com a justificativa.
    [HttpPost("nao-executada")]
    public async Task<ActionResult<ItemChecklistDto>> NaoExecutada(Guid checklistId, Guid itemId, [FromBody] NaoFoiPossivelExecutarDto dto, CancellationToken ct)
        => Ok(await tarefas.RegistrarNaoExecutadaAsync(checklistId, itemId, dto, ct));

    [HttpPost("validar")]
    public async Task<ActionResult<ItemChecklistDto>> Validar(Guid checklistId, Guid itemId, CancellationToken ct)
        => Ok(await tarefas.ValidarAsync(checklistId, itemId, ct));

    [HttpPost("reprovar")]
    public async Task<ActionResult<ItemChecklistDto>> Reprovar(Guid checklistId, Guid itemId, [FromBody] ReprovarTarefaDto dto, CancellationToken ct)
        => Ok(await tarefas.ReprovarAsync(checklistId, itemId, dto, ct));

    [HttpGet("fotos/{fotoId:guid}")]
    public async Task<IActionResult> Foto(Guid checklistId, Guid itemId, Guid fotoId, CancellationToken ct)
    {
        var (conteudo, tipo) = await tarefas.AbrirFotoAsync(checklistId, itemId, fotoId, ct);
        return File(conteudo, tipo);
    }
}
