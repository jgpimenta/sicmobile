using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetoController(ProjetoService projetoService) : ControllerBase
{
    /// Projetos visíveis ao usuário logado (executores veem só os que têm checklist atribuído a eles).
    [HttpGet("meus")]
    public async Task<IActionResult> Meus(CancellationToken ct)
    {
        var projetos = await projetoService.ListarParaUsuarioAsync(User.ObterUsuarioId(), ct);
        return Ok(projetos.Select(p => new { p.Id, p.NumeroSicmobile, p.NumeroProcesso, p.Objeto, p.Status }));
    }

    [HttpPost]
    [Authorize(Policy = Policies.GestaoOuAdmin)] // perfil Admin ou Gestao (claim "perfil" do JWT)
    public async Task<IActionResult> Criar([FromBody] CriarProjetoDto dto, CancellationToken ct)
    {
        var criado = await projetoService.CriarAsync(dto.ParaEntidade(), ct);
        return CreatedAtAction(nameof(Meus), null,
            new { criado.Id, criado.NumeroSicmobile, criado.NumeroProcesso, criado.Objeto, criado.Status });
    }
}