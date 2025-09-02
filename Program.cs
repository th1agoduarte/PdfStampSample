using System.Text.Json;
using PdfSignerConsole;

Console.WriteLine("=== PDF Tools (PdfSharpCore) ===");
Console.WriteLine("1) Carimbar (texto/imagem)");
Console.WriteLine("2) Listar campos (gera JSON template)");
Console.WriteLine("3) Preencher formulário via JSON");
Console.Write("Escolha (1/2/3): ");
var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        StampFlow();
        break;
    case "2":
        ListFieldsFlow();
        break;
    case "3":
        FillFormFlow();
        break;
    default:
        Console.WriteLine("Opção inválida.");
        break;
}

static void StampFlow()
{
    Console.Write("PDF de entrada: ");
    var input = (Console.ReadLine() ?? "").Trim('"');

    Console.Write("PDF de saída: ");
    var output = (Console.ReadLine() ?? "").Trim('"');

    Console.Write("Página (1 = primeira): ");
    var page = int.Parse(Console.ReadLine() ?? "1");

    Console.Write("Posição X (pt): ");
    var x = double.Parse(Console.ReadLine() ?? "100");

    Console.Write("Posição Y (pt): ");
    var y = double.Parse(Console.ReadLine() ?? "100");

    Console.Write("Digite o texto da assinatura OU o caminho da imagem (PNG/JPG): ");
    var txtOrImg = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(txtOrImg) && File.Exists(txtOrImg!))
    {
        Console.Write("Largura da imagem (pt, vazio = auto): ");
        var wStr = Console.ReadLine();
        Console.Write("Altura da imagem (pt, vazio = auto): ");
        var hStr = Console.ReadLine();

        double? w = string.IsNullOrWhiteSpace(wStr) ? null : double.Parse(wStr!);
        double? h = string.IsNullOrWhiteSpace(hStr) ? null : double.Parse(hStr!);

        PdfStampService.Carimbar(input, output, page,
            caminhoImagem: txtOrImg, x: x, y: y, larguraImg: w, alturaImg: h);
    }
    else
    {
        PdfStampService.Carimbar(input, output, page,
            nomeDoInput: txtOrImg, x: x, y: y);
    }

    Console.WriteLine($"OK! Gerado: {output}");
}

static void ListFieldsFlow()
{
    Console.Write("PDF de entrada: ");
    var input = (Console.ReadLine() ?? "").Trim('"');

    Console.Write("Salvar JSON template em (ex.: campos.json): ");
    var jsonOut = (Console.ReadLine() ?? "").Trim('"');

    var fields = FormFillService.ListarCamposComoTemplate(input);
    var json = JsonSerializer.Serialize(fields, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(jsonOut, json);

    Console.WriteLine($"OK! Template salvo em: {jsonOut}");
}

static void FillFormFlow()
{
    Console.Write("PDF de entrada: ");
    var input = (Console.ReadLine() ?? "").Trim('"');

    Console.Write("JSON com valores: ");
    var jsonPath = (Console.ReadLine() ?? "").Trim('"');

    Console.Write("PDF de saída: ");
    var output = (Console.ReadLine() ?? "").Trim('"');

    var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(jsonPath)) ?? new();
    FormFillService.PreencherCampos(input, output, dict);

    Console.WriteLine($"OK! Formulário preenchido em: {output}");
}
