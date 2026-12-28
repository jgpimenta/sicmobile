namespace SicMobile.Api.Common;

public static class CpfUtil
{
    /// Aceita o CPF com ou sem pontuação e devolve só os 11 dígitos, ou null se ele for inválido.
    public static string? Normalizar(string? texto)
    {
        var cpf = texto?.Trim().Replace(".", "").Replace("-", "");
        if (cpf is not { Length: 11 } || !cpf.All(char.IsAsciiDigit) || cpf.Distinct().Count() == 1)
            return null;

        return Digito(cpf, 9) == cpf[9] && Digito(cpf, 10) == cpf[10] ? cpf : null;
    }

    /// ***.456.789-**
    public static string Mascarar(string cpf)
        => cpf.Length == 11 ? $"***.{cpf[3..6]}.{cpf[6..9]}-**" : "***";

    /// Dígito verificador calculado sobre os primeiros "tamanho" dígitos.
    private static char Digito(string cpf, int tamanho)
    {
        var soma = 0;
        for (var i = 0; i < tamanho; i++)
            soma += (cpf[i] - '0') * (tamanho + 1 - i);

        var resto = soma % 11;
        return (char)('0' + (resto < 2 ? 0 : 11 - resto));
    }
}
