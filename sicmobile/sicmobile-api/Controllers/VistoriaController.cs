using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

/// Vistorias (visitas) e respostas do checklist. Qualquer perfil com acesso ao projeto
/// pode iniciar uma vistoria; só quem a iniciou responde, conclui ou cancela (Admin/Gestao também cancelam).
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Policies.Internos)]
public class VistoriaController(VistoriaService vistorias) : ControllerBase
{
    /// GET /api/vistoria?projetoId=...
    [HttpGet]
    public async Task<ActionResult<List<VistoriaResumoDto>>> Listar([FromQuery] Guid projetoId, CancellationToken ct)
        => Ok(await vistorias.ListarPorProjetoAsync(projetoId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VistoriaDto>> Obter(Guid id, CancellationToken ct)
        => Ok(await vistorias.ObterAsync(id, ct));

    /// Inicia a vistoria. Devolve 201 quando cria e 200 quando o ClientId já existia.
    [HttpPost]
    public async Task<ActionResult<VistoriaDto>> Iniciar([FromBody] IniciarVistoriaDto dto, CancellationToken ct)
    {
        var (vistoria, criada) = await vistorias.IniciarAsync(dto, ct);
        return criada ? CreatedAtAction(nameof(Obter), new { id = vistoria.Id }, vistoria) : Ok(vistoria);
    }

    /// Grava ou atualiza uma ou mais respostas do checklist.
    [HttpPut("{id:guid}/respostas")]
    public async Task<ActionResult<VistoriaDto>> SalvarRespostas(Guid id, [FromBody] SalvarRespostasDto dto, CancellationToken ct)
        => Ok(await vistorias.SalvarRespostasAsync(id, dto, ct));

    [HttpPost("{id:guid}/concluir")]
    public async Task<ActionResult<VistoriaDto>> Concluir(Guid id, [FromBody] FinalizarVistoriaDto? dto, CancellationToken ct)
        => Ok(await vistorias.ConcluirAsync(id, dto ?? new FinalizarVistoriaDto(null), ct));

    [HttpPost("{id:guid}/cancelar")]
    public async Task<ActionResult<VistoriaDto>> Cancelar(Guid id, [FromBody] FinalizarVistoriaDto? dto, CancellationToken ct)
        => Ok(await vistorias.CancelarAsync(id, dto ?? new FinalizarVistoriaDto(null), ct));
}
