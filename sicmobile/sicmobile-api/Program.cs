using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Auth;
using SicMobile.Api.Infrastructure.Data.Context;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Scalar.AspNetCore;
using SicMobile.Api.Common;
using SicMobile.Api.Common.Exceptions;
using SicMobile.Api.Application.Services;

// Números e datas são lidos do mesmo jeito em qualquer servidor. Em um Windows em português, a latitude
// "-23.55052" do formulário de envio da foto seria lida como -2355052, porque lá o ponto separa milhares.
CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// ─── Logging com Serilog ─────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/sicmobile-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ---------- Uploads (fotos e planilhas Excel) ----------
var maxRequestBodyBytes = builder.Configuration.GetValue<long?>("Uploads:MaxRequestBodyBytes") ?? 26_214_400; // 25 MB
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = maxRequestBodyBytes);
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = maxRequestBodyBytes);

// ---------- Proxy reverso (IP real para rate limit e logs) ----------
// Só confia em X-Forwarded-* vindo de proxies explicitamente listados em Proxy:KnownProxies.
var knownProxies = builder.Configuration.GetSection("Proxy:KnownProxies").Get<string[]>() ?? [];
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownProxies.Clear();
    o.KnownNetworks.Clear();
    foreach (var ip in knownProxies)
        if (System.Net.IPAddress.TryParse(ip, out var address))
            o.KnownProxies.Add(address);
});

// ─── Banco de Dados ──────────────────────────────────────────────────────────
builder.Services.AddDbContext<SicMobileDbContext>(o =>
    o.UseSqlServer(
        builder.Configuration.GetConnectionString("SicMobileDb"),
        sql => sql.EnableRetryOnFailure()));  // Azure SQL pode sofrer falhas transitórias

// ---------- Controllers e JSON (enums estritos) ----------
builder.Services
    .AddControllers()
    .AddJsonOptions(o =>
    {
        // Enums trafegam como texto; números soltos são rejeitados.
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// ---------- Swagger (somente dev/staging, ver pipeline) ----------
builder.Services.AddOpenApi();

// ---------- Autenticação JWT (token próprio emitido após login Gov.br) ----------
builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;

        bearer.MapInboundClaims = false; // mantém "sub" e "perfil" como estão
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = SicMobileClaims.UserId,
            RoleClaimType = SicMobileClaims.Perfil
        };
    });

builder.Services.AddGovBrIntegration(builder.Configuration);

// ---------- Autorização (seguro por padrão) ----------
builder.Services
    .AddAuthorizationBuilder()
    // Todo endpoint exige login, a menos que use [AllowAnonymous] (ex.: /autenticacao/govbr).
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Policies.AdminOnly, p => p.RequireClaim(SicMobileClaims.Perfil,
        nameof(PerfilUsuario.Admin)))
    .AddPolicy(Policies.GestaoOuAdmin, p => p.RequireClaim(SicMobileClaims.Perfil,
        nameof(PerfilUsuario.Admin), nameof(PerfilUsuario.Gestao)))
    .AddPolicy(Policies.Internos, p => p.RequireClaim(SicMobileClaims.Perfil,
        nameof(PerfilUsuario.Admin), nameof(PerfilUsuario.Gestao),
        nameof(PerfilUsuario.Colaborador), nameof(PerfilUsuario.Usuario)));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAccessScopeProvider, HttpAccessScopeProvider>();

// ---------- CORS (Angular web + Capacitor mobile) ----------
// Cors:AllowedOrigins deve conter a URL do portal e as origens do Capacitor:
// http://localhost, https://localhost (Android) e capacitor://localhost (iOS).
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicies.Frontend, policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("Content-Disposition"); // download de PDF no Angular
                                                          // Sem AllowCredentials: a autenticação é por header Bearer, não por cookie.
    });
});

// ---------- Rate limiting (login Gov.br) ----------
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    o.AddPolicy(RateLimitPolicies.Login, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    o.OnRejected = async (context, cancellationToken) =>
    {
        var response = context.HttpContext.Response;

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        await response.WriteAsJsonAsync(new
        {
            status = StatusCodes.Status429TooManyRequests,
            message = "Muitas tentativas. Aguarde um instante antes de tentar novamente."
        }, cancellationToken);
    };
});

// ---------- Health checks ----------
builder.Services
    .AddHealthChecks()
    .AddDbContextCheck<SicMobileDbContext>("sqlserver", tags: ["ready"]);

builder.Services.AddScoped<JwtTokenService>();

// ---------- Serviços da aplicação ----------
builder.Services.AddScoped<ProjetoService>();
builder.Services.AddScoped<ChecklistService>();
builder.Services.AddScoped<TarefaService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddSingleton<ArmazenamentoFotos>();
builder.Services.AddSingleton<MarcaDaguaService>();

// ─── Pipeline HTTP ───────────────────────────────────────────────────────────
var app = builder.Build();

// Tratamento de erro vale para todos os ambientes. Detalhes técnicos só em Development.
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var erro = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;

    var (status, mensagem) = erro switch
    {
        // Mensagem fixa: não expor o texto da exceção (evita enumeração de usuários).
        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Não autenticado ou sem permissão."),
        // Erros esperados (404, 400, 403, 409, 422): a mensagem é escrita para o usuário.
        AppException appEx => (appEx.StatusCode, appEx.Message),
        // Outra pessoa alterou o mesmo registro entre a leitura e a gravação (rowversion).
        DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Este registro acabou de ser alterado por outra pessoa. Atualize e tente de novo."),
        _ => (StatusCodes.Status500InternalServerError, "Ocorreu um erro inesperado.")
    };

    if (erro is not null && status == StatusCodes.Status500InternalServerError)
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>()
            .LogError(erro, "Erro não tratado em {Metodo} {Caminho}",
                context.Request.Method, context.Request.Path);
    }

    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(new
    {
        status,
        message = mensagem,
        details = app.Environment.IsDevelopment() ? erro?.ToString() : null
    });
}));

app.UseSerilogRequestLogging();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseForwardedHeaders();

if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.MapOpenApi();              // gera /openapi/v1.json
    app.MapScalarApiReference();   // interface em /scalar/v1
}

app.UseCors(CorsPolicies.Frontend);

// Sem UseStaticFiles: fotos e documentos de vistoria são evidências e só podem ser
// servidos por endpoint autenticado, nunca por URL pública.

app.UseRateLimiter();

// A ORDEM ABAIXO É OBRIGATÓRIA.
// UseAuthentication popula o User a partir do token; UseAuthorization usa esse User.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Liveness: a aplicação responde. Readiness: a aplicação e o SQL Server respondem.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();