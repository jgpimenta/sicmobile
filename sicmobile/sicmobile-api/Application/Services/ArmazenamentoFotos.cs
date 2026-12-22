namespace SicMobile.Api.Application.Services;

/// Guarda os arquivos das fotos fora da web pública. A pasta vem de Uploads:PastaFotos
/// (absoluta, ou relativa à pasta da API); sem configuração, usa App_Data/fotos.
public class ArmazenamentoFotos(IConfiguration configuracao, IWebHostEnvironment ambiente)
{
    private readonly string _raiz = Path.GetFullPath(
        configuracao["Uploads:PastaFotos"] is { Length: > 0 } pasta ? pasta : Path.Combine("App_Data", "fotos"),
        ambiente.ContentRootPath);

    /// Devolve a extensão conforme o conteúdo real do arquivo, ou null se não for JPEG nem PNG.
    public static string? IdentificarExtensao(ReadOnlySpan<byte> conteudo)
    {
        if (conteudo.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])) return ".jpg";
        if (conteudo.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])) return ".png";
        return null;
    }

    public async Task SalvarAsync(string caminhoRelativo, byte[] conteudo, CancellationToken ct)
    {
        var caminho = Path.Combine(_raiz, caminhoRelativo);
        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        await File.WriteAllBytesAsync(caminho, conteudo, ct);
    }

    public Stream? Abrir(string caminhoRelativo)
    {
        var caminho = Path.Combine(_raiz, caminhoRelativo);
        return File.Exists(caminho) ? File.OpenRead(caminho) : null;
    }

    public void Remover(string caminhoRelativo) => File.Delete(Path.Combine(_raiz, caminhoRelativo));
}
