using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SicMobile.Api.Common;
using SicMobile.Api.Infrastructure.Auth;

namespace SicMobile.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController(GovBrAutenticacaoService govBr) : ControllerBase
{
    /// Recebe id_token e access_token do IDP.SP e devolve o JWT do SICMOBILE.
    /// Erros de autenticação são convertidos em 401 pelo GlobalExceptionHandler.
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    [HttpPost("govbr")]
    public async Task<IActionResult> LoginGovBr([FromBody] GovBrLoginDTO dto, CancellationToken ct)
    {
        var resultado = await govBr.AutenticarAsync(dto, ct);

        if (resultado is null)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                mensagem = "Seu CPF não está cadastrado no SIC-MOBILE. Procure a Secretaria de Esportes."
            });
        }

        return Ok(new
        {
            token = resultado.Token,
            idToken = resultado.IdToken,
            nome = resultado.Nome,
            perfil = resultado.Perfil.ToString()
        });
    }
}