using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Application.Services;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Policies.GestaoOuAdmin)]
public class UsuarioController(UsuarioService usuarios) : ControllerBase
{
    /// GET /api/usuario?busca=maria - usuários ativos que podem ser designados como executores.
    [HttpGet]
    public async Task<ActionResult<List<UsuarioResumoDto>>> Listar([FromQuery] string? busca, CancellationToken ct)
        => Ok(await usuarios.ListarAtivosAsync(busca, ct));
}
