using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Data.Context;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SicMobile.Api.Infrastructure.Auth;

/// Dados enviados pelo front após o redirect do Gov.br.
public sealed class GovBrLoginDTO
{
    [Required(ErrorMessage = "O code é obrigatório.")]
    public string Code { get; init; } = string.Empty;

    [Required(ErrorMessage = "O code_verifier é obrigatório.")]
    public string CodeVerifier { get; init; } = string.Empty;

    [Required(ErrorMessage = "O redirect_uri é obrigatório.")]
    public string RedirectUri { get; init; } = string.Empty;

    [Required(ErrorMessage = "O nonce é obrigatório.")]
    public string Nonce { get; init; } = string.Empty;
}

public sealed record GovBrLoginResultado(string Token, string IdToken, string Nome, PerfilUsuario Perfil);

public sealed class GovBrAutenticacaoService(
    HttpClient http,
    IOptions<GovBrOptions> options,
    ConfigurationManager<OpenIdConnectConfiguration> oidcConfig,
    SicMobileDbContext db,
    JwtTokenService jwt,
    ILogger<GovBrAutenticacaoService> logger)
{
    private static readonly string[] Niveis = ["bronze", "prata", "ouro"];

    // MapInboundClaims = false mantém "sub", "nonce" e "preferred_username" com o nome original do IDP.
    private static readonly JwtSecurityTokenHandler Handler = new() { MapInboundClaims = false };

    public async Task<GovBrLoginResultado?> AutenticarAsync(GovBrLoginDTO dto, CancellationToken ct)
    {
        var gov = options.Value;
        var metadata = await oidcConfig.GetConfigurationAsync(ct);

        // 1. Troca o code por tokens (cliente confidencial: envia client_secret).
        var (idToken, accessToken) = await TrocarCodigoAsync(dto, metadata.TokenEndpoint, gov, ct);

        // 2. Valida o id_token e confere o nonce enviado no início do login.
        var claims = ValidarIdToken(idToken, metadata, gov.ClientId);
        if (claims.FindFirst("nonce")?.Value != dto.Nonce)
            throw new UnauthorizedAccessException("Nonce do token Gov.br não confere.");

        var sub = claims.FindFirst("sub")?.Value
                  ?? throw new UnauthorizedAccessException("Token Gov.br sem sub.");
        var cpf = GovBrParser.ObterCpf(claims.FindFirst("preferred_username")?.Value)
                  ?? throw new UnauthorizedAccessException("CPF ausente ou inválido no token Gov.br.");

        // 3. Selo: consultado no govbr-service com o access_token.
        var nivel = await ObterNivelSeloAsync(accessToken, gov.GovBrServiceBaseUrl, ct);
        if (nivel is null || Array.IndexOf(Niveis, nivel) < Array.IndexOf(Niveis, gov.SeloMinimo))
        {
            logger.LogWarning("Login negado: selo Gov.br insuficiente (encontrado: {Nivel}).", nivel ?? "nenhum");
            throw new UnauthorizedAccessException("Selo Gov.br insuficiente para acessar o SICMOBILE.");
        }

        // 4. Só entra quem já foi cadastrado. Não cria usuário automaticamente.
        var usuario = await db.Usuarios.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Cpf == cpf, ct);
        if (usuario is null)
        {
            logger.LogInformation("Login negado: CPF não cadastrado no SICMOBILE.");
            return null;
        }
        if (!usuario.Ativo)
            throw new UnauthorizedAccessException("Usuário inativo.");

        usuario.GovBrSub = sub;
        usuario.Nome = claims.FindFirst("name")?.Value ?? usuario.Nome;
        usuario.Email = claims.FindFirst("email")?.Value ?? usuario.Email;
        usuario.Telefone = claims.FindFirst("phone_number")?.Value ?? usuario.Telefone;
        usuario.DtAtualizacao = DateTime.UtcNow;

        var entidades = await db.VinculosEntidadeUsuario
            .Where(v => v.UsuarioId == usuario.Id && v.Ativo)
            .Select(v => v.EntidadeId)
            .ToListAsync(ct);

        await db.SaveChangesAsync(ct);

        return new GovBrLoginResultado(jwt.GerarToken(usuario, entidades), idToken, usuario.Nome, usuario.Perfil);
    }

    private async Task<(string IdToken, string AccessToken)> TrocarCodigoAsync(
        GovBrLoginDTO dto, string tokenEndpoint, GovBrOptions gov, CancellationToken ct)
    {
        using var resp = await http.PostAsync(tokenEndpoint, new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = gov.ClientId,
                ["client_secret"] = gov.ClientSecret,
                ["code"] = dto.Code,
                ["redirect_uri"] = dto.RedirectUri,
                ["code_verifier"] = dto.CodeVerifier
            }), ct);

        if (!resp.IsSuccessStatusCode)
        {
            // Só o status. O corpo pode trazer detalhes que não devem ir para o log.
            logger.LogWarning("IDP.SP recusou a troca do código (HTTP {Status}).", (int)resp.StatusCode);
            throw new UnauthorizedAccessException("Não foi possível obter os tokens do Gov.br.");
        }

        var json = await resp.Content.ReadFromJsonAsync<RespostaToken>(cancellationToken: ct)
                   ?? throw new UnauthorizedAccessException("Resposta inválida do Gov.br.");

        return (json.IdToken, json.AccessToken);
    }

    private ClaimsPrincipal ValidarIdToken(string idToken, OpenIdConnectConfiguration metadata, string clientId)
    {
        // Token malformado é entrada do cliente: 401, nunca 500.
        if (!Handler.CanReadToken(idToken))
        {
            logger.LogWarning("ID token Gov.br com formato inválido.");
            throw new UnauthorizedAccessException("Token Gov.br inválido.");
        }

        var parametros = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = metadata.Issuer,
            ValidateAudience = true,
            ValidAudience = clientId,
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = metadata.SigningKeys,
            ValidateLifetime = true
        };

        try
        {
            return Handler.ValidateToken(idToken, parametros, out _);
        }
        catch (Exception ex) when (ex is SecurityTokenException or ArgumentException)
        {
            // Só o tipo da exceção no log: a mensagem pode conter partes do token.
            logger.LogWarning("ID token Gov.br rejeitado ({Tipo}).", ex.GetType().Name);
            throw new UnauthorizedAccessException("Token Gov.br inválido.");
        }
    }

    private async Task<string?> ObterNivelSeloAsync(string accessToken, string baseUrl, CancellationToken ct)
    {
        var uri = new Uri(new Uri(baseUrl.TrimEnd('/') + "/"), "userinfo/confiabilidades");

        using var req = new HttpRequestMessage(HttpMethod.Get, uri);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var resp = await http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "govbr-service retornou {Status}. WWW-Authenticate: {Auth}",
                (int)resp.StatusCode,
                resp.Headers.WwwAuthenticate.ToString());
            throw new UnauthorizedAccessException("Não foi possível confirmar o selo Gov.br.");
        }

        using var stream = await resp.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        return GovBrParser.MelhorNivel(doc.RootElement);
    }

    private sealed class RespostaToken
    {
        [JsonPropertyName("id_token")]
        public string IdToken { get; init; } = string.Empty;

        [JsonPropertyName("access_token")]
        public string AccessToken { get; init; } = string.Empty;
    }
}