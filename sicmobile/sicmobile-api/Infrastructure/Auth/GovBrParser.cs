using System.Text.Json;

namespace SicMobile.Api.Infrastructure.Auth;

public static class GovBrParser
{
    private static readonly string[] Niveis = ["bronze", "prata", "ouro"];

    public static string? ObterCpf(string? preferredUsername)
    {
        var cpf = preferredUsername?.Trim();
        return cpf is { Length: 11 } && cpf.All(char.IsDigit) ? cpf : null;
    }

    public static string? MelhorNivel(JsonElement elemento)
    {
        var melhor = -1;
        Visitar(elemento);
        return melhor >= 0 ? Niveis[melhor] : null;

        void Visitar(JsonElement e)
        {
            switch (e.ValueKind)
            {
                case JsonValueKind.String:
                    melhor = Math.Max(melhor, Array.IndexOf(Niveis, e.GetString()?.ToLowerInvariant()));
                    break;
                case JsonValueKind.Object:
                    foreach (var p in e.EnumerateObject()) Visitar(p.Value);
                    break;
                case JsonValueKind.Array:
                    foreach (var i in e.EnumerateArray()) Visitar(i);
                    break;
            }
        }
    }
}