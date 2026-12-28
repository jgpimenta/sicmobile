using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Application.DTOs;
using SicMobile.Api.Common;
using SicMobile.Api.Common.Exceptions;
using SicMobile.Api.Domain.Entities;
using SicMobile.Api.Domain.Enums;
using SicMobile.Api.Infrastructure.Auth;
using SicMobile.Api.Infrastructure.Data.Context;

namespace SicMobile.Api.Application.Services;

public class UsuarioService(SicMobileDbContext db, IAccessScopeProvider escopo)
{
    /// Usuários ativos, para escolher os executores do checklist. Busca opcional por nome ou e-mail.
    public async Task<List<UsuarioResumoDto>> ListarAtivosAsync(string? busca, CancellationToken ct)
    {
        var query = db.Usuarios.AsNoTracking().Where(u => u.Ativo);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(u => u.Nome.Contains(termo) || u.Email.Contains(termo));
        }

        return await query.OrderBy(u => u.Nome)
            .Select(u => new UsuarioResumoDto(u.Id, u.Nome, u.Email, u.Perfil))
            .ToListAsync(ct);
    }

    /// Todos os usuários, inclusive os inativos, para a tela de cadastro.
    public async Task<List<UsuarioListaDto>> ListarCadastroAsync(CancellationToken ct)
    {
        var usuarios = await db.Usuarios.AsNoTracking().OrderBy(u => u.Nome).ToListAsync(ct);
        return usuarios.Select(u => new UsuarioListaDto(
            u.Id, u.Nome, u.Email, CpfUtil.Mascarar(u.Cpf), u.Perfil,
            u.Ativo, JaAcessou(u), PodeGerir(u.Perfil))).ToList();
    }

    public async Task<UsuarioDto> ObterAsync(Guid id, CancellationToken ct)
        => ParaDto(await ObterEditavelAsync(id, ct));

    public async Task<UsuarioDto> CriarAsync(CriarUsuarioDto dto, CancellationToken ct)
    {
        var perfil = dto.Perfil!.Value;
        ExigirPermissao(perfil);

        var usuario = new Usuario
        {
            Cpf = await ValidarCpfAsync(dto.Cpf, null, ct),
            Nome = dto.Nome.Trim(),
            Email = dto.Email.Trim(),
            Telefone = TextoOuNulo(dto.Telefone),
            Perfil = perfil
        };

        db.Usuarios.Add(usuario);
        await SalvarAsync(ct);
        return ParaDto(usuario);
    }

    public async Task<UsuarioDto> AtualizarAsync(Guid id, AtualizarUsuarioDto dto, CancellationToken ct)
    {
        var usuario = await ObterEditavelAsync(id, ct);
        var perfil = dto.Perfil!.Value;
        var ativo = dto.Ativo!.Value;
        ExigirPermissao(perfil);

        // Evita que a pessoa se tranque para fora. Também garante que sempre reste um Admin.
        if (id == escopo.UsuarioId && (perfil != usuario.Perfil || !ativo))
            throw new RegraNegocioException("Você não pode mudar o próprio perfil nem se inativar.");

        if (CpfUtil.Normalizar(dto.Cpf) != usuario.Cpf)
        {
            // Depois do primeiro acesso, o CPF identifica quem fez os envios.
            if (JaAcessou(usuario))
                throw new RegraNegocioException("O CPF não pode mudar depois que o usuário já acessou o sistema.");
            usuario.Cpf = await ValidarCpfAsync(dto.Cpf, id, ct);
        }

        usuario.Nome = dto.Nome.Trim();
        usuario.Email = dto.Email.Trim();
        usuario.Telefone = TextoOuNulo(dto.Telefone);
        usuario.Perfil = perfil;
        usuario.Ativo = ativo;
        usuario.DtAtualizacao = DateTime.UtcNow;

        await SalvarAsync(ct);
        return ParaDto(usuario);
    }

    private async Task<Usuario> ObterEditavelAsync(Guid id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct)
                      ?? throw new NaoEncontradoException("Usuário não encontrado.");
        ExigirPermissao(usuario.Perfil);
        return usuario;
    }

    /// Só um Admin cadastra ou altera um Admin. Os demais perfis ficam com Admin e Gestao.
    private bool PodeGerir(PerfilUsuario perfil)
        => perfil != PerfilUsuario.Admin || escopo.Perfil == PerfilUsuario.Admin;

    private void ExigirPermissao(PerfilUsuario perfil)
    {
        if (!PodeGerir(perfil))
            throw new SemPermissaoException("Só um administrador pode cadastrar ou alterar outro administrador.");
    }

    private async Task<string> ValidarCpfAsync(string informado, Guid? idAtual, CancellationToken ct)
    {
        var cpf = CpfUtil.Normalizar(informado) ?? throw new ValidacaoException("CPF inválido.");
        if (await db.Usuarios.AnyAsync(u => u.Cpf == cpf && u.Id != idAtual, ct))
            throw CpfRepetido();
        return cpf;
    }

    private async Task SalvarAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Duas pessoas cadastraram o mesmo CPF ao mesmo tempo: o índice único barrou a segunda.
            throw CpfRepetido();
        }
    }

    private static ConflitoException CpfRepetido()
        => new("Já existe um usuário com este CPF. Ele pode estar inativo.");

    /// O "sub" do Gov.br só é gravado no primeiro login.
    private static bool JaAcessou(Usuario usuario) => usuario.GovBrSub.Length > 0;

    private static string? TextoOuNulo(string? texto)
        => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private UsuarioDto ParaDto(Usuario u) => new(
        u.Id, u.Nome, u.Email, u.Telefone, u.Cpf, u.Perfil, u.Ativo, JaAcessou(u), u.Id == escopo.UsuarioId);
}
