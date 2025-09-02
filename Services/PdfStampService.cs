using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using PdfSharpCore.Drawing;

namespace PdfSignerConsole;

public static class PdfStampService
{
    public static double MmToPt(double mm) => mm * 2.83465;

    public static void Carimbar(
        string pdfEntrada,
        string pdfSaida,
        int paginaAlvo,
        string? nomeDoInput = null,
        string? caminhoImagem = null,
        double x = 100, double y = 100,
        double? larguraImg = null, double? alturaImg = null)
    {
        if (!File.Exists(pdfEntrada))
            throw new FileNotFoundException($"Arquivo PDF de entrada não encontrado: {pdfEntrada}");

        using var doc = PdfReader.Open(pdfEntrada, PdfDocumentOpenMode.Modify);

        if (paginaAlvo < 1 || paginaAlvo > doc.PageCount)
            throw new ArgumentOutOfRangeException(nameof(paginaAlvo), $"PDF tem {doc.PageCount} páginas.");

        var page = doc.Pages[paginaAlvo - 1];
        using var gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

        if (!string.IsNullOrWhiteSpace(nomeDoInput))
        {
            var font = new XFont("Arial", 12, XFontStyle.Bold);
            gfx.DrawString(nomeDoInput, font, XBrushes.Black, new XPoint(x, y));
        }

        if (!string.IsNullOrWhiteSpace(caminhoImagem) && File.Exists(caminhoImagem))
        {
            using var img = XImage.FromFile(caminhoImagem);

            double w = larguraImg ?? img.PointWidth;
            double h = alturaImg ?? img.PointHeight;

            if (larguraImg.HasValue && !alturaImg.HasValue)
            {
                var ratio = larguraImg.Value / img.PointWidth;
                h = img.PointHeight * ratio;
            }
            else if (!larguraImg.HasValue && alturaImg.HasValue)
            {
                var ratio = alturaImg.Value / img.PointHeight;
                w = img.PointWidth * ratio;
            }

            gfx.DrawImage(img, x, y - h, w, h);
        }

        doc.Save(pdfSaida);
    }
}
