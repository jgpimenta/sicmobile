using System.Globalization;
using SkiaSharp;
using SicMobile.Api.Common;
using SicMobile.Api.Common.Exceptions;

namespace SicMobile.Api.Application.Services;

public sealed record DadosMarcaDagua(double Latitude, double Longitude, DateTime DataHoraUtc, string Cpf, string CodigoChecklist);

/// Estampa os dados da captura em uma faixa no rodapé da foto (RF-06) e devolve um JPEG novo.
public class MarcaDaguaService
{
    // Limite da imagem aberta em memória (4 bytes por pixel): evita que um arquivo pequeno
    // e muito comprimido derrube a API.
    private const long MaxPixels = 64_000_000;
    private const int QualidadeJpeg = 90;

    private static readonly CultureInfo Brasil = CultureInfo.GetCultureInfo("pt-BR");

    // Fonte embutida na API: servidores Linux podem não ter nenhuma instalada.
    private static readonly SKTypeface Fonte = CarregarFonte();

    public byte[] Estampar(byte[] original, DadosMarcaDagua dados)
    {
        using var imagem = AbrirNaPosicaoCorreta(original);
        using var canvas = new SKCanvas(imagem);

        string[] linhas =
        [
            $"{HorarioBrasilia.DeUtc(dados.DataHoraUtc).ToString("dd/MM/yyyy HH:mm:ss", Brasil)} (horário de Brasília)",
            string.Create(CultureInfo.InvariantCulture, $"Lat {dados.Latitude:F6}  Long {dados.Longitude:F6}"),
            $"CPF {FormatarCpf(dados.Cpf)}",
            $"Código {dados.CodigoChecklist}"
        ];

        // Tamanho proporcional à foto; se alguma linha não couber na largura, reduz tudo por igual.
        var tamanho = Math.Max(12f, Math.Min(imagem.Width, imagem.Height) / 28f);
        using var fonte = new SKFont(Fonte, tamanho);
        var maiorLinha = linhas.Max(l => fonte.MeasureText(l));
        var larguraUtil = imagem.Width - 2 * tamanho * 0.6f;
        if (maiorLinha > larguraUtil) fonte.Size = tamanho = tamanho * larguraUtil / maiorLinha;

        var margem = tamanho * 0.6f;
        var alturaLinha = tamanho * 1.3f;
        var topo = imagem.Height - (linhas.Length * alturaLinha + 2 * margem);

        using var fundo = new SKPaint { Color = new SKColor(0, 0, 0, 160) };
        using var texto = new SKPaint { Color = SKColors.White, IsAntialias = true };
        canvas.DrawRect(0, topo, imagem.Width, imagem.Height - topo, fundo);
        for (var i = 0; i < linhas.Length; i++)
            canvas.DrawText(linhas[i], margem, topo + margem + i * alturaLinha + tamanho, SKTextAlign.Left, fonte, texto);

        canvas.Flush();
        using var jpeg = imagem.Encode(SKEncodedImageFormat.Jpeg, QualidadeJpeg);
        return jpeg.ToArray();
    }

    /// Celulares costumam gravar a foto "deitada" e indicar a rotação no EXIF, que se perde ao
    /// regravar. Por isso a rotação é aplicada aos pixels antes de estampar.
    private static SKBitmap AbrirNaPosicaoCorreta(byte[] original)
    {
        using var dados = SKData.CreateCopy(original);
        using var codec = SKCodec.Create(dados) ?? throw ImagemInvalida();

        if ((long)codec.Info.Width * codec.Info.Height > MaxPixels)
            throw new ValidacaoException("A resolução da foto é maior que o permitido (64 megapixels).");

        var lida = new SKBitmap(codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        if (codec.GetPixels(lida.Info, lida.GetPixels()) != SKCodecResult.Success)
        {
            lida.Dispose();
            throw ImagemInvalida();   // inclui foto que chegou incompleta
        }

        if (codec.EncodedOrigin == SKEncodedOrigin.TopLeft) return lida;

        using (lida)
        {
            float w = lida.Width, h = lida.Height;
            var (matriz, trocaLados) = codec.EncodedOrigin switch
            {
                SKEncodedOrigin.TopRight => (new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1), false),
                SKEncodedOrigin.BottomRight => (new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1), false),
                SKEncodedOrigin.BottomLeft => (new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1), false),
                SKEncodedOrigin.LeftTop => (new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1), true),
                SKEncodedOrigin.RightTop => (new SKMatrix(0, -1, h, 1, 0, 0, 0, 0, 1), true),
                SKEncodedOrigin.RightBottom => (new SKMatrix(0, -1, h, -1, 0, w, 0, 0, 1), true),
                SKEncodedOrigin.LeftBottom => (new SKMatrix(0, 1, 0, -1, 0, w, 0, 0, 1), true),
                _ => (SKMatrix.Identity, false)
            };

            var corrigida = trocaLados
                ? new SKBitmap(lida.Height, lida.Width, lida.ColorType, lida.AlphaType)
                : new SKBitmap(lida.Width, lida.Height, lida.ColorType, lida.AlphaType);
            using var canvas = new SKCanvas(corrigida);
            canvas.SetMatrix(matriz);
            canvas.DrawBitmap(lida, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
            canvas.Flush();
            return corrigida;
        }
    }

    private static ValidacaoException ImagemInvalida() =>
        new("Não foi possível ler a foto. Tire outra e envie de novo.");

    private static string FormatarCpf(string cpf) =>
        cpf.Length == 11 && cpf.All(char.IsAsciiDigit) ? $"{cpf[..3]}.{cpf[3..6]}.{cpf[6..9]}-{cpf[9..]}" : cpf;

    private static SKTypeface CarregarFonte()
    {
        using var recurso = typeof(MarcaDaguaService).Assembly.GetManifestResourceStream("Lato-Regular.ttf")
                            ?? throw new InvalidOperationException("Fonte da marca d'água não encontrada na API.");
        return SKTypeface.FromStream(recurso);
    }
}
