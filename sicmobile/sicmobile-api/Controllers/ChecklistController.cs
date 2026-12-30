using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

/// Checklists de um projeto e seus itens. Consultar: Admin, Gestao e os executores designados.
/// Criar: Admin e Gestao. Editar: Admin e quem criou o checklist. Validar a finalização: só quem criou o checklist.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChecklistController(ChecklistService checklists) : ControllerBase
{
    /// GET /api/checklist, ou ?projetoId=... para ver só os de um projeto (tela de avaliação e consulta).
    [HttpGet]
    public async Task<ActionResult<List<ChecklistResumoDto>>> Listar([FromQuery] Guid? projetoId, CancellationToken ct)
        => Ok(await checklists.ListarAsync(projetoId, ct));

    /// Checklists em andamento atribuídos ao usuário logado (tela inicial do app).
    [HttpGet("meus")]
    public async Task<ActionResult<List<ChecklistResumoDto>>> Meus(CancellationToken ct)
        => Ok(await checklists.ListarAtribuidosAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ChecklistDto>> Obter(Guid id, CancellationToken ct)
        => Ok(await checklists.ObterAsync(id, ct));

    [HttpPost]
    [Authorize(Policy = Policies.GestaoOuAdmin)]
    public async Task<ActionResult<ChecklistDto>> Criar([FromBody] CriarChecklistDto dto, CancellationToken ct)
    {
        var criado = await checklists.CriarAsync(dto, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// Altera nome, data de entrega, executores e itens.
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.GestaoOuAdmin)]
    public async Task<ActionResult<ChecklistDto>> Atualizar(Guid id, [FromBody] AtualizarChecklistDto dto, CancellationToken ct)
        => Ok(await checklists.AtualizarAsync(id, dto, ct));

    [HttpPost("{id:guid}/validar-finalizacao")]
    [Authorize(Policy = Policies.GestaoOuAdmin)]
    public async Task<ActionResult<ChecklistDto>> ValidarFinalizacao(Guid id, CancellationToken ct)
        => Ok(await checklists.ValidarFinalizacaoAsync(id, ct));

    [HttpPost("{id:guid}/itens")]
    [Authorize(Policy = Policies.GestaoOuAdmin)]
    public async Task<ActionResult<ItemChecklistDto>> AdicionarItem(Guid id, [FromBody] ItemChecklistEntradaDto dto, CancellationToken ct)
    {
        var item = await checklists.AdicionarItemAsync(id, dto, ct);
        return CreatedAtAction(nameof(Obter), new { id }, item);
    }

    [HttpPut("{id:guid}/itens/{itemId:guid}")]
    [Authorize(Policy = Policies.GestaoOuAdmin)]
    public async Task<ActionResult<ItemChecklistDto>> AtualizarItem(Guid id, Guid itemId, [FromBody] ItemChecklistEntradaDto dto, CancellationToken ct)
        => Ok(await checklists.AtualizarItemAsync(id, itemId, dto, ct));

    [HttpDelete("{id:guid}/itens/{itemId:guid}")]
    [Authorize(Policy = Policies.GestaoOuAdmin)]
    public async Task<IActionResult> RemoverItem(Guid id, Guid itemId, CancellationToken ct)
    {
        await checklists.RemoverItemAsync(id, itemId, ct);
        return NoContent();
    }
}
