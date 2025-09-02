using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using PdfSharpCore.Pdf.AcroForms;

namespace PdfSignerConsole;

public static class FormFillService
{
    public static Dictionary<string, string> ListarCamposComoTemplate(string pdfEntrada)
    {
        using var doc = PdfReader.Open(pdfEntrada, PdfDocumentOpenMode.ReadOnly);
        var form = doc.AcroForm ?? throw new InvalidOperationException("PDF não possui AcroForm.");

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Enumerar(form.Fields))
            map[f.Name] = "";
        return map;
    }

    public static void PreencherCampos(string pdfEntrada, string pdfSaida, IDictionary<string, string> valores)
    {
        using var doc = PdfReader.Open(pdfEntrada, PdfDocumentOpenMode.Modify);
        var form = doc.AcroForm ?? throw new InvalidOperationException("PDF não possui AcroForm.");

        form.Elements.SetBoolean("/NeedAppearances", true);

        var fields = Enumerar(form.Fields).ToDictionary(f => f.Name, f => f, StringComparer.OrdinalIgnoreCase);

        foreach (var (nome, valor) in valores)
        {
            if (!fields.TryGetValue(nome, out var field))
            {
                Console.WriteLine($"[AVISO] Campo não encontrado: {nome}");
                continue;
            }

            switch (field)
            {
                case PdfTextField tf:
                    tf.Text = valor ?? "";
                    break;

                case PdfCheckBoxField cb:
                    cb.Checked = InterpretBool(valor);
                    break;

                case PdfComboBoxField combo:
                    if (int.TryParse(valor, out var idx))
                        combo.SelectedIndex = idx;
                    else
                        combo.Elements.SetString("/V", valor ?? "");
                    break;

                case PdfListBoxField list:
                    if (int.TryParse(valor, out var idx2))
                        list.SelectedIndex = idx2;
                    else
                        list.Elements.SetString("/V", valor ?? "");
                    break;

                case PdfRadioButtonField radio:
                    if (int.TryParse(valor, out var rIndex))
                        radio.SelectedIndex = rIndex;
                    else if (!string.IsNullOrWhiteSpace(valor))
                        radio.Elements.SetName("/V", valor); // <<<<< aqui é o ponto
                    break;

                default:
                    Console.WriteLine($"[AVISO] Tipo não tratado: {field.GetType().Name} ({nome})");
                    break;
            }
        }

        doc.Save(pdfSaida);
    }

    private static IEnumerable<PdfAcroField> Enumerar(PdfAcroField.PdfAcroFieldCollection fields)
    {
        // Itera pelos nomes e resolve via indexador para evitar InvalidCast (PdfReference -> PdfAcroField)
        foreach (string name in fields.Names)
        {
            var field = fields[name];
            if (field == null) continue;

            yield return field;

            if (field is PdfGenericField gf && gf.Fields != null && gf.Fields.Count() > 0)
            {
                foreach (var child in Enumerar(gf.Fields))
                    yield return child;
            }
        }
    }

    private static bool InterpretBool(string? s) =>
        !string.IsNullOrEmpty(s) &&
        (s.Equals("true", StringComparison.OrdinalIgnoreCase) ||
         s.Equals("on", StringComparison.OrdinalIgnoreCase) ||
         s.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
         s.Equals("1") ||
         s.Equals("checked", StringComparison.OrdinalIgnoreCase));
}
