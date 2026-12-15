using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetoController(ProjetoService projetoService) : ControllerBase
{
    /// Projetos visíveis ao usuário logado (escopo por entidade para Operadores).
    [HttpGet("meus")]
    public async Task<IActionResult> Meus(CancellationToken ct)
    {
        var projetos = await projetoService.ListarParaUsuarioAsync(User.ObterUsuarioId(), ct);
        return Ok(projetos.Select(p => new { p.Id, p.NumeroProcesso, p.Objeto, p.Status, p.EntidadeId }));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Gestor")]
    public async Task<IActionResult> Criar([FromBody] Projeto dto, CancellationToken ct)
    {
        try
        {
            var criado = await projetoService.CriarAsync(dto, ct);
            return CreatedAtAction(nameof(Meus), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}