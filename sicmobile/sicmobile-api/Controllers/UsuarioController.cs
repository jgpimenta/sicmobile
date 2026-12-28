using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

/// Cadastro dos usuários que podem entrar pelo Gov.br. Só um Admin cadastra ou altera outro Admin.
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Policies.GestaoOuAdmin)]
public class UsuarioController(UsuarioService usuarios) : ControllerBase
{
    /// GET /api/usuario?busca=maria - usuários ativos que podem ser designados como executores.
    [HttpGet]
    public async Task<ActionResult<List<UsuarioResumoDto>>> Listar([FromQuery] string? busca, CancellationToken ct)
        => Ok(await usuarios.ListarAtivosAsync(busca, ct));

    /// Todos os usuários, inclusive os inativos, com o CPF mascarado (tela de cadastro).
    [HttpGet("cadastro")]
    public async Task<ActionResult<List<UsuarioListaDto>>> ListarCadastro(CancellationToken ct)
        => Ok(await usuarios.ListarCadastroAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UsuarioDto>> Obter(Guid id, CancellationToken ct)
        => Ok(await usuarios.ObterAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Criar([FromBody] CriarUsuarioDto dto, CancellationToken ct)
    {
        var criado = await usuarios.CriarAsync(dto, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// Não há exclusão: para tirar o acesso, envie ativo = false.
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UsuarioDto>> Atualizar(Guid id, [FromBody] AtualizarUsuarioDto dto, CancellationToken ct)
        => Ok(await usuarios.AtualizarAsync(id, dto, ct));
}
