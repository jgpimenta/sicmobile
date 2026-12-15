namespace SicMobile.Api.Infrastructure.Auth;

public static class SicMobileClaims
{
    public const string UserId = "sub";
    public const string Perfil = "perfil";
    public const string EntidadeId = "entidade_id";
}

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string GestaoOuAdmin = "GestaoOuAdmin";
    public const string Internos = "Internos";
}
